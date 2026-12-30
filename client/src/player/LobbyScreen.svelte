<script lang="ts">
    import Glitter from '../shared/components/Glitter.svelte';
    import type { PlayerSnapshot, TeamId } from '../shared/contracts';
    import { gameTitle } from '../shared/connection/gameTitle.svelte';
    import { fr } from '../shared/i18n/fr';
    import TeamChoice from './TeamChoice.svelte';

    interface Props {
        snapshot: PlayerSnapshot;
        /** Whether the page shows the state of the server. */
        interactive: boolean;
        onchooseteam: (teamId: TeamId) => void;
    }

    let { snapshot, interactive, onchooseteam }: Props = $props();

    // Also shown to a player who joined during the game, until they choose their team.
    const status = $derived(
        !snapshot.canChooseTeam
            ? fr.player.waiting
            : snapshot.phase !== 'Lobby'
              ? fr.player.team.chooseLate
              : snapshot.teamId === null
                ? fr.player.team.choose
                : fr.player.waiting,
    );
</script>

<main>
    <Glitter />
    <h1 class="gold-title">{gameTitle.current}</h1>
    <div class="card">
        <p class="heading">{fr.player.registeredAs}</p>
        <!-- Plain text interpolation: Svelte escapes it, so a nickname is never read as HTML. -->
        <p class="nickname">{snapshot.nickname}</p>
    </div>
    <p class="status" role="status">{status}</p>
    {#if snapshot.canChooseTeam}
        <TeamChoice
            teams={snapshot.teams}
            teamId={snapshot.teamId}
            {interactive}
            onchoose={onchooseteam}
        />
        {#if snapshot.teamId !== null}
            <p>{fr.player.team.change}</p>
        {/if}
    {/if}
    <div class="dots" aria-hidden="true">
        <span></span>
        <span></span>
        <span></span>
    </div>
</main>

<style>
    main {
        position: relative;
        isolation: isolate;
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 40px;
        min-height: 100vh;
        min-height: 100dvh;
        padding: 40px 28px;
        overflow: hidden;
        text-align: center;
    }

    h1,
    p {
        margin: 0;
    }

    h1 {
        font-size: min(40px, 12vw);
        line-height: 1.1;
    }

    .card {
        width: 100%;
        max-width: 26rem;
        overflow: hidden;
        border: var(--card-line) solid var(--color-line);
        border-radius: 28px;
        background: var(--color-surface);
        box-shadow: var(--shadow-raised);
        color: var(--color-on-surface);
    }

    .heading {
        padding: 14px 16px;
        border-bottom: var(--card-line) solid var(--color-line);
        background: var(--color-night);
        font-size: 17px;
        font-weight: 800;
    }

    .nickname {
        padding: 32px 16px 38px;
        font-size: min(68px, 17vw);
        font-weight: 800;
        color: var(--color-accent);
        line-height: 1;
        letter-spacing: -0.03em;
        overflow-wrap: anywhere;
    }

    .status {
        font-size: 22px;
        font-weight: 700;
        line-height: 1.3;
        text-wrap: pretty;
    }

    .dots {
        display: flex;
        gap: 10px;
    }

    .dots span {
        width: 16px;
        height: 16px;
        border-radius: 50%;
        background: var(--gold);
    }

    @media (prefers-reduced-motion: no-preference) {
        .dots span {
            animation: twinkle 1.8s ease-in-out infinite;
        }

        .dots span:nth-child(2) {
            animation-delay: 0.3s;
        }

        .dots span:nth-child(3) {
            animation-delay: 0.6s;
        }
    }
</style>
