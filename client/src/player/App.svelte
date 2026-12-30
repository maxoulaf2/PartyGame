<script lang="ts">
    import { onMount } from 'svelte';
    import ConnectionIndicator from '../shared/components/ConnectionIndicator.svelte';
    import ViewBoundary from '../shared/components/ViewBoundary.svelte';
    import WaitingScreen from '../shared/components/WaitingScreen.svelte';
    import WinterBackdrop from '../shared/components/WinterBackdrop.svelte';
    import type { PlayerRoundIntent, PlayerSnapshot } from '../shared/contracts';
    import {
        localCodeStorage,
        playerNicknameKey,
        playerTokenKey,
    } from '../shared/connection/codeStorage';
    import { playerIntentsKey } from '../shared/connection/intentQueue.svelte';
    import { watchBuild } from '../shared/connection/buildCheck';
    import { gameTitle, watchGameTitle } from '../shared/connection/gameTitle.svelte';
    import { ClockSync } from '../shared/connection/clockSync.svelte';
    import { ConnectionStatus } from '../shared/connection/connectionStatus.svelte';
    import { reportRoundTrips } from '../shared/connection/roundTripReport.svelte';
    import { createGameConnection } from '../shared/connection/gameHub';
    import { connectErrorReporting } from '../shared/errors/errorReporting';
    import { PlayerSession } from '../shared/connection/playerSession.svelte';
    import { SnapshotStore } from '../shared/connection/snapshotStore.svelte';
    import { fr } from '../shared/i18n/fr';
    import { selectGameScreen } from '../shared/gameScreen';
    import { findPlayerView } from '../modes/registry';
    import FinalScreen from './FinalScreen.svelte';
    import JoinForm from './JoinForm.svelte';
    import LobbyScreen from './LobbyScreen.svelte';
    import RankingScreen from './RankingScreen.svelte';
    import RoundIntroScreen from './RoundIntroScreen.svelte';

    const game = new SnapshotStore<PlayerSnapshot>();
    const connection = createGameConnection();
    const session = new PlayerSession(
        game,
        localCodeStorage(playerTokenKey),
        localCodeStorage(playerNicknameKey),
        localCodeStorage(playerIntentsKey),
        connection,
    );
    const clock = new ClockSync(connection);
    const status = new ConnectionStatus(() => session.synchronized);

    const screen = $derived(game.current && selectGameScreen(game.current, findPlayerView));
    // In teams, the standing is the one of the team.
    const standing = $derived(game.current?.teamStanding ?? game.current?.standing ?? null);
    const team = $derived(
        game.current?.teamStanding && game.current.teamName !== null
            ? { name: game.current.teamName, score: game.current.teamStanding.score }
            : null,
    );
    const send = (intent: PlayerRoundIntent) => session.sendRoundIntent(intent);
    // Those of the round shown only, which are intents of its mode.
    const pending = $derived(
        screen?.kind === 'round'
            ? session.pendingIntents.filter((intent) => intent.roundId === screen.round.roundId)
            : [],
    );

    onMount(() => {
        const stopStatus = status.start();
        // Before the session starts the connection, so as not to miss the first one, nor the welcome.
        const stopClock = clock.start();
        // For the game master console, which shows how well each phone and the TV screen reach the server.
        const stopRoundTrips = reportRoundTrips(connection, clock);
        const stopBuild = watchBuild(connection);
        const stopTitle = watchGameTitle(connection);
        const stopErrors = connectErrorReporting(connection, game);
        const stopSession = session.start();
        return () => {
            stopStatus();
            stopClock();
            stopRoundTrips();
            stopBuild();
            stopTitle();
            stopErrors();
            stopSession();
        };
    });
</script>

<WinterBackdrop />

<!-- What fails to render gives way to the waiting screen, with nothing to tap, until the next
     snapshot: the view of a round as the rest of the page. -->
{#snippet inProgress()}
    <WaitingScreen title={gameTitle.current} message={fr.player.inProgress} />
{/snippet}

<ViewBoundary shown={game.current} fallback={inProgress}>
    {#if session.joined && game.current && screen}
        {#if game.current.pausedAt !== null}
            <!-- Nothing to tap until the game master resumes the game. -->
            <WaitingScreen title={gameTitle.current} message={fr.player.paused} />
        {:else if screen.kind === 'lobby' || game.current.canChooseTeam}
            <!-- A late arrival plays once in a team: they choose it first, whatever the screen. -->
            <LobbyScreen
                snapshot={game.current}
                interactive={status.interactive}
                onchooseteam={(teamId) => void session.chooseTeam(teamId)}
            />
        {:else if screen.kind === 'roundIntro'}
            <RoundIntroScreen round={screen.round} />
        {:else if screen.kind === 'round'}
            {@const ModeView = screen.component}
            <ViewBoundary shown={game.current} fallback={inProgress}>
                <!-- A new round starts its view afresh: nothing of the previous one lingers. -->
                {#key screen.round.roundId}
                    <ModeView
                        view={screen.view}
                        round={screen.round}
                        score={game.current.score}
                        inTeam={game.current.teamId !== null}
                        {clock}
                        interactive={status.interactive}
                        {send}
                        {pending}
                    />
                {/key}
            </ViewBoundary>
        {:else if screen.kind === 'betweenRounds' && standing}
            <RankingScreen round={screen.round} {standing} score={game.current.score} {team} />
        {:else if screen.kind === 'finished'}
            <FinalScreen
                {standing}
                score={game.current.score}
                {team}
                finishedAt={game.current.finishedAt}
                {clock}
            />
        {:else}
            {@render inProgress()}
        {/if}
    {:else if session.status !== 'registering'}
        <!-- A phone that joined before waits for the server to recognize it, never on the form. -->
        <WaitingScreen title={gameTitle.current} message={fr.player.resuming} />
    {:else if session.gamePending}
        <!-- Nobody registers while the game master may yet resume the game. -->
        <WaitingScreen title={gameTitle.current} message={fr.player.gamePending} />
    {:else}
        <JoinForm {session} interactive={status.interactive} />
    {/if}
</ViewBoundary>

<ConnectionIndicator {status} />
