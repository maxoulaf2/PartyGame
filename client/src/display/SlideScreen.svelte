<script lang="ts">
    import WaitingScreen from '../shared/components/WaitingScreen.svelte';
    import type { SlideView } from '../shared/contracts';
    import { gameTitle } from '../shared/connection/gameTitle.svelte';
    import { fr } from '../shared/i18n/fr';

    interface Props {
        slide: SlideView;
        /** Whether the game is paused: the video waits with it. */
        paused: boolean;
        /** Whether the browser refuses to play sound until a click: a video then waits for it. */
        audioLocked: boolean;
        reportMediaFailure: (url: string) => void;
    }

    let { slide, paused, audioLocked, reportMediaFailure }: Props = $props();

    // A media file that cannot be played leaves its text alone, or the waiting screen: never a
    // broken image on the TV, and the game master hears of it.
    let failed = $state<string | null>(null);
    const videoUrl = $derived(slide.videoUrl !== failed ? slide.videoUrl : null);
    const imageUrl = $derived(slide.imageUrl !== failed ? slide.imageUrl : null);
    const hasMedia = $derived(videoUrl !== null || imageUrl !== null);

    function mediaFailed(url: string) {
        failed = url;
        reportMediaFailure(url);
    }

    // Played once, then held on its last image: a pause stops it, the end of the pause plays it on.
    let video = $state<HTMLVideoElement | null>(null);
    $effect(() => {
        if (video === null) {
            return;
        }
        if (paused || audioLocked) {
            video.pause();
        } else if (!video.ended) {
            // Refused while the page still finds out whether the audio is locked: played after the click.
            video.play().catch(() => {});
        }
    });
</script>

{#if hasMedia}
    <main class="media">
        {#if videoUrl !== null}
            {@const src = videoUrl}
            <!-- Its sound is part of the slide, whatever the setting of the ambient sound. A pack gives
                 no captions file: its text, if any, shows below. -->
            <!-- svelte-ignore a11y_media_has_caption -->
            <video
                bind:this={video}
                {src}
                autoplay
                playsinline
                preload="auto"
                aria-label={slide.text ?? fr.display.slide}
                onerror={() => mediaFailed(src)}
            ></video>
        {:else if imageUrl !== null}
            {@const src = imageUrl}
            <img
                {src}
                alt={slide.text === null ? fr.display.slide : ''}
                onerror={() => mediaFailed(src)}
            />
        {/if}
        {#if slide.text !== null}
            <!-- Plain text interpolation: Svelte escapes it, so the pack never injects HTML. -->
            <p class="caption">{slide.text}</p>
        {/if}
    </main>
{:else if slide.text !== null}
    <main class="text">
        <p class="gold-title">{slide.text}</p>
    </main>
{:else}
    <WaitingScreen title={gameTitle.current} message={fr.display.continuing} />
{/if}

<style>
    main {
        position: relative;
        display: grid;
        place-items: center;
        width: 100vw;
        height: 100vh;
        overflow: hidden;
    }

    /* The whole screen, black bars around a media file of another shape: nothing of it is cropped,
       an exception to the margin TVs may crop, since it is the content of the pack. */
    .media {
        background: #000;
    }

    video,
    img {
        width: 100%;
        height: 100%;
        object-fit: contain;
    }

    p {
        margin: 0;
        overflow-wrap: anywhere;
        white-space: pre-line;
        text-align: center;
    }

    /* Over the media file, within the 5% margin TVs may crop, on a band dark enough for 7:1. */
    .caption {
        position: absolute;
        bottom: 5vh;
        max-width: 90vw;
        padding: 0.3em 0.8em;
        border-radius: var(--radius);
        background: rgb(0 0 0 / 85%);
        color: #fff;
        font-size: 5vh;
        font-weight: 700;
        line-height: 1.2;
    }

    /* Alone, large and centred within the 5% margin TVs may crop. */
    .text {
        padding: 5vh 5vw;
    }

    .text p {
        max-width: 90vw;
        font-size: 9vh;
        line-height: 1.15;
    }
</style>
