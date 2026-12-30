<script lang="ts">
    import { onMount } from 'svelte';
    import { fade } from 'svelte/transition';
    import ConnectionIndicator from '../shared/components/ConnectionIndicator.svelte';
    import ViewBoundary from '../shared/components/ViewBoundary.svelte';
    import WaitingScreen from '../shared/components/WaitingScreen.svelte';
    import WinterBackdrop from '../shared/components/WinterBackdrop.svelte';
    import type { DisplayRoundView, DisplaySnapshot } from '../shared/contracts';
    import { watchBuild } from '../shared/connection/buildCheck';
    import { gameTitle, watchGameTitle } from '../shared/connection/gameTitle.svelte';
    import { ClockSync } from '../shared/connection/clockSync.svelte';
    import { ConnectionStatus } from '../shared/connection/connectionStatus.svelte';
    import { reportRoundTrips } from '../shared/connection/roundTripReport.svelte';
    import {
        connectDisplay,
        reportAudio,
        reportMediaFailure,
    } from '../shared/connection/displayConnection';
    import { createGameConnection } from '../shared/connection/gameHub';
    import { composeJoinUrl } from '../shared/connection/joinUrl';
    import { connectErrorReporting } from '../shared/errors/errorReporting';
    import { SnapshotStore } from '../shared/connection/snapshotStore.svelte';
    import { fill } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';
    import { playerNamer } from '../shared/i18n/teamText';
    import { selectGameScreen, type GameScreen } from '../shared/gameScreen';
    import { pausedClock } from '../shared/pausedClock';
    import { findDisplayView } from '../modes/registry';
    import { AmbientSound } from './ambientSound';
    import { unlockAudio } from './audioUnlock';
    import FinalRankingScreen from './FinalRankingScreen.svelte';
    import JoinCodeCorner from './JoinCodeCorner.svelte';
    import LobbyScreen from './LobbyScreen.svelte';
    import RankingScreen from './RankingScreen.svelte';
    import RoundIntroScreen from './RoundIntroScreen.svelte';
    import SlideScreen from './SlideScreen.svelte';
    import { screenChangeMilliseconds, screenIn, screenOut } from './screenChange';

    const game = new SnapshotStore<DisplaySnapshot>();
    const connection = createGameConnection();
    const clock = new ClockSync(connection);
    // The TV screen has nothing to wait for but its snapshot, marked stale while disconnected.
    const status = new ConnectionStatus(() => game.fresh);

    type DisplayScreen = GameScreen<
        DisplayRoundView,
        NonNullable<ReturnType<typeof findDisplayView>>
    >;
    const screen: DisplayScreen | null = $derived(
        game.current && selectGameScreen(game.current, findDisplayView),
    );
    // A pack the game master previews from the lobby, shown by the view of its mode as in a game.
    const preview = $derived(screen?.kind === 'lobby' ? (game.current?.preview ?? null) : null);
    // The lobby shows the QR code already, as does the screen it shows while waiting.
    const joinCodeAddress = $derived(
        game.current?.joinCodeShown &&
            (screen?.kind === 'roundIntro' ||
                screen?.kind === 'round' ||
                screen?.kind === 'betweenRounds' ||
                screen?.kind === 'finished')
            ? game.current.joinAddress
            : null,
    );
    // The introduction, which hides the lobby until the game master moves on from its last slide.
    const intro = $derived(screen?.kind === 'lobby' ? (game.current?.slide ?? null) : null);
    // What changes the screen, and starts it afresh: a new round, step of a preview or ranking
    // replaces the previous one, never lingering in it. The phases of a round stay within its view.
    const screenKey = $derived.by(() => {
        if (screen?.kind === 'round') {
            return `round/${screen.round.roundId}`;
        }
        if (preview) {
            return `preview/${preview.round.roundId}/${preview.step.number}`;
        }
        if (intro) {
            return `intro/${intro.number}`;
        }
        if (screen?.kind === 'slide') {
            return `slide/${game.current?.round?.roundId}/${game.current?.slide?.number}`;
        }
        if (screen?.kind === 'roundIntro' || screen?.kind === 'betweenRounds') {
            return `${screen.kind}/${screen.round.roundId}`;
        }
        return game.current?.phase === 'ResumePending' ? 'resumePending' : (screen?.kind ?? null);
    });
    const mediaFailed = (url: string) => reportMediaFailure(connection, url);
    const paused = $derived(game.current?.pausedAt ?? null);
    // While paused, the countdowns of the round stand still with the time they had left.
    const roundClock = $derived(pausedClock(clock, paused));

    // Sent by the server to the kiosk of the Pi alone, where nobody sees its console (ADR 0006).
    let gameMasterCode = $state<string | null>(null);
    // Only before the game starts or resumes: once it runs, the players watching the TV need not see it.
    const gameMasterCodeShown = $derived(
        game.current?.phase === 'Lobby' || game.current?.phase === 'ResumePending',
    );

    // Null until the browser tells: no button flashes on a screen whose audio plays already.
    let audioUnlocked = $state<boolean | null>(null);
    const announceAudio = () => {
        if (audioUnlocked !== null) {
            reportAudio(connection, audioUnlocked);
        }
    };
    async function checkAudio() {
        audioUnlocked = await unlockAudio();
        announceAudio();
    }

    // The music of the lobby and the jingles, which the TV screen picks from its snapshots. Played
    // again once the click on « Démarrer » unlocks the audio.
    const ambient = new AmbientSound();
    $effect(() => {
        if (game.current && audioUnlocked !== false) {
            ambient.update(game.current, clock.serverNow());
        }
    });

    onMount(() => {
        const stopStatus = status.start();
        // Before the connection starts, so as not to miss the first one, nor the welcome.
        const stopClock = clock.start();
        // For the game master console, which shows how well each phone and the TV screen reach the server.
        const stopRoundTrips = reportRoundTrips(connection, clock);
        const stopBuild = watchBuild(connection);
        const stopTitle = watchGameTitle(connection);
        const stopErrors = connectErrorReporting(connection, game);
        const stopCode = connection.on('ReceiveGameMasterCode', ({ code }) => {
            gameMasterCode = code;
        });
        // Told again at every announcement: a restarted server forgets it.
        const disconnect = connectDisplay(game, connection, announceAudio);
        void checkAudio();
        return () => {
            stopStatus();
            stopClock();
            stopRoundTrips();
            stopBuild();
            stopTitle();
            stopErrors();
            stopCode();
            disconnect();
        };
    });
</script>

<WinterBackdrop tv />

<!-- Never an empty screen: what fails to render gives way to the waiting screen until the next
     snapshot, the view of a round as the rest of the page. -->
{#snippet continuing()}
    <WaitingScreen title={gameTitle.current} message={fr.display.continuing} />
{/snippet}

<ViewBoundary shown={game.current} fallback={continuing}>
    <!-- The screen going out fades away over the one coming in, stacked in the same place: never
         an empty screen between them. Going out, a screen keeps what it showed. -->
    <div class="screens">
        <!-- Keyed by the screen: the one going out keeps its last value, never reading the next one. -->
        {#each [{ key: screenKey, snapshot: game.current, screen, preview }] as shown (shown.key)}
            <div class="screen" in:screenIn out:screenOut>
                {@render current(shown.snapshot, shown.screen, shown.preview)}
            </div>
        {/each}
    </div>
</ViewBoundary>

{#snippet current(
    snapshot: DisplaySnapshot | null,
    screen: DisplayScreen | null,
    preview: DisplaySnapshot['preview'],
)}
    {#if screen?.kind === 'round'}
        {@const ModeView = screen.component}
        <ViewBoundary shown={snapshot} fallback={continuing}>
            <ModeView
                view={screen.view}
                round={screen.round}
                clock={roundClock}
                playerName={playerNamer(snapshot?.players ?? [], snapshot?.teams ?? [])}
                reportMediaFailure={mediaFailed}
            />
        </ViewBoundary>
    {:else if preview}
        {@const PreviewView = preview.view ? findDisplayView(preview.view) : null}
        <ViewBoundary shown={snapshot} fallback={continuing}>
            {#if preview.slide}
                <SlideScreen
                    slide={preview.slide}
                    paused={false}
                    audioLocked={audioUnlocked === false}
                    reportMediaFailure={mediaFailed}
                />
            {:else if PreviewView && preview.view}
                <PreviewView
                    view={preview.view}
                    round={preview.round}
                    {clock}
                    playerName={(nickname) => nickname}
                    reportMediaFailure={mediaFailed}
                />
            {:else}
                {@render continuing()}
            {/if}
        </ViewBoundary>
        <p class="preview-banner" role="status">
            {fr.display.previewBanner} · {fill(fr.game.previewPosition, {
                number: preview.round.number,
                count: preview.round.count,
                step: preview.step.number,
                steps: preview.step.count,
            })}
        </p>
    {:else if snapshot?.slide && (screen?.kind === 'slide' || screen?.kind === 'lobby')}
        <!-- Over the whole screen: nothing else of the game shows, not even the QR code. -->
        <ViewBoundary shown={snapshot} fallback={continuing}>
            <SlideScreen
                slide={snapshot.slide}
                paused={snapshot.pausedAt !== null}
                audioLocked={audioUnlocked === false}
                reportMediaFailure={mediaFailed}
            />
        </ViewBoundary>
    {:else if screen?.kind === 'roundIntro'}
        <RoundIntroScreen round={screen.round} />
    {:else if snapshot && screen?.kind === 'betweenRounds'}
        <RankingScreen {snapshot} round={screen.round} />
    {:else if snapshot && screen?.kind === 'finished'}
        <FinalRankingScreen {snapshot} {clock} />
    {:else if snapshot?.phase === 'ResumePending'}
        <!-- Restarted, the server waits for the game master: the game comes back as it was. Its
             address, shown nowhere else meanwhile, lets the game master reach the console on a
             network they do not know. -->
        <WaitingScreen
            title={gameTitle.current}
            message={fr.display.resumePending}
            detail={snapshot.joinAddress
                ? fill(fr.display.resumePendingAddress, {
                      url: composeJoinUrl(snapshot.joinAddress, location),
                  })
                : null}
        />
    {:else if snapshot}
        <!-- Outside a round and the rankings, the lobby stays on screen with what is going on: its
             QR code still lets late arrivals join, since registration stays open. -->
        <LobbyScreen
            {snapshot}
            notice={screen?.kind === 'waiting' ? fr.display.inProgress : null}
        />
    {:else}
        <!-- Until the server first answers, the TV screen waits neutrally. -->
        <WaitingScreen title={gameTitle.current} message={fr.display.waiting} />
    {/if}
{/snippet}

{#if paused !== null}
    <!-- Over the current screen, which stays as it was: the game resumes where it stood. -->
    <div class="paused" role="status" transition:fade={{ duration: screenChangeMilliseconds }}>
        <p>{fr.display.paused}</p>
    </div>
{/if}

{#if joinCodeAddress}
    <JoinCodeCorner joinAddress={joinCodeAddress} />
{/if}

{#if audioUnlocked === false}
    <!-- Over the current screen, which goes on underneath: a TV reloaded during the game needs a
         click again. It stays until the click unlocks the audio. -->
    <button type="button" class="start-audio" onclick={checkAudio}>{fr.display.startAudio}</button>
{/if}

<ConnectionIndicator {status} tv />

{#if gameMasterCode && gameMasterCodeShown}
    <p class="game-master-code" class:over-slide={intro !== null}>
        {#if intro !== null && game.current?.joinAddress}
            <!-- The lobby shows it otherwise: nobody sees the console of the server on the Pi. -->
            {fill(fr.display.resumePendingAddress, {
                url: composeJoinUrl(game.current.joinAddress, location),
            })} ·
        {/if}
        {fill(fr.display.gameMasterCode, { code: gameMasterCode })}
    </p>
{/if}

<style>
    /* Every screen fills the TV screen, and its zoom in or out stays within it. */
    .screens {
        display: grid;
        overflow: hidden;
    }

    .screen {
        grid-area: 1 / 1;
        min-width: 0;
    }

    /* Over the view of the step, within the 5% margin TVs may crop: nobody takes it for a game. */
    .preview-banner {
        position: fixed;
        top: 5vh;
        right: 5vw;
        z-index: 1;
        margin: 0;
        padding: var(--space-s) var(--space-m);
        border: var(--card-line) solid var(--color-line);
        border-radius: var(--radius);
        background: var(--gold);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
        font-size: 2.5rem;
        font-weight: 800;
    }

    /* Under the QR code, which late arrivals may still scan during the pause. */
    .paused {
        position: fixed;
        inset: 0;
        z-index: 1;
        display: grid;
        place-items: center;
        background: color-mix(in srgb, var(--color-bg) 75%, transparent);
    }

    .paused p {
        margin: 0;
        padding: var(--space-m) var(--space-l);
        border: var(--card-line) solid var(--color-line);
        border-radius: calc(26 * var(--u));
        background: var(--gold);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
        font-size: 8rem;
        font-weight: 800;
    }

    /* Small and plain, so as not to draw the eye, but at 7:1 on the background; within the 5%
       margin TVs may crop, over every screen. */
    .game-master-code {
        position: fixed;
        right: 5vw;
        bottom: 5vh;
        z-index: 1;
        margin: 0;
        color: var(--color-text-muted);
        font-size: 1.5rem;
        font-weight: 600;
        pointer-events: none;
    }

    /* Over any image: a band dark enough for 7:1. */
    .game-master-code.over-slide {
        padding: 0.2em 0.6em;
        border-radius: var(--radius);
        background: rgb(0 0 0 / 85%);
        color: #fff;
    }

    /* Above the QR code of the lobby, within the 5% margin TVs may crop. */
    .start-audio {
        position: fixed;
        top: 5vh;
        left: 5vw;
        z-index: 2;
        width: 34vw;
        padding: var(--space-s) var(--space-m);
        border: var(--card-line) solid var(--color-line);
        border-radius: var(--radius);
        background: var(--gold);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
        font: inherit;
        font-size: 3rem;
        font-weight: 700;
        cursor: pointer;
    }
</style>
