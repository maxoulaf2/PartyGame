<script lang="ts">
    import Countdown from '../../shared/components/Countdown.svelte';
    import FullScreenImage from '../../shared/components/FullScreenImage.svelte';
    import type { QuizChoiceLetter, QuizDisplayView } from '../../shared/contracts';
    import { countText } from '../../shared/i18n/countText';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import type { DisplayViewProps } from '../../shared/modeViews';
    import ChoiceMarker from './ChoiceMarker.svelte';
    import { choiceColor } from './choiceTheme';
    import CorrectMark from './CorrectMark.svelte';

    let { view, round, clock, reportMediaFailure }: DisplayViewProps<QuizDisplayView> = $props();

    // An image that cannot be loaded leaves the question on screen without it: never a broken
    // image on the TV, and the game master hears of it.
    let failedImage = $state<string | null>(null);
    // Once revealed, the room looks at who chose what: the image gives way to the nicknames.
    const image = $derived(
        view.reveal === null && view.imageUrl !== failedImage ? view.imageUrl : null,
    );

    const fullScreen = $derived(view.imageFullScreen && image !== null);

    function imageFailed(url: string) {
        failedImage = url;
        reportMediaFailure(url);
    }

    /** The players who chose `letter`, in order of arrival, once revealed. */
    function chosenBy(letter: QuizChoiceLetter) {
        return view.reveal?.answers.filter((answer) => answer.choice === letter) ?? [];
    }

    const locked = $derived(view.phase === 'Locked');
    const everybodyAnswered = $derived(view.answeredCount === view.participantCount);

    const unanswered = $derived(
        view.reveal?.answers.filter((answer) => answer.choice === null) ?? [],
    );

    // Long texts take a smaller type, so that a question of 200 characters, its image and four
    // choices of 80 characters still fit at once.
    const longQuestion = $derived((view.text?.length ?? 0) > 80);
    const longChoices = $derived(view.choices.some((choice) => choice.text.length > 40));
    // A reveal of long texts, or of many players, keeps the smaller type of the nicknames as well.
    const crowded = $derived(
        view.reveal !== null && (longQuestion || longChoices || view.reveal.answers.length > 12),
    );
</script>

<main
    inert={fullScreen}
    class:revealed={view.reveal !== null}
    class:crowded
    class:illustrated={image !== null && view.text !== null}
>
    <header>
        <p class="round">{round.title}</p>
        <div class="status">
            <p class="progress">
                {fill(fr.modes.quiz.question, {
                    number: view.questionNumber,
                    count: view.questionCount,
                })}
            </p>
            {#if view.phase !== 'Revealed'}
                <!-- How many answered, never what: the choices stay secret until the reveal. The
                     answers open with the first choice shown; the count keeps its room before, so
                     that nothing moves as it shows. -->
                <p class="answered" class:shown={view.participantCount > 0}>
                    {fill(fr.modes.quiz.answered, {
                        answered: view.answeredCount,
                        participants: view.participantCount,
                    })}
                </p>
                <!-- The countdown and the end of the answers on top of each other, the room of the
                     widest kept from the start. -->
                <p class="answers-end">
                    <span class="countdown" class:shown={view.answersCloseAt !== null}>
                        <Countdown
                            closeAt={view.answersCloseAt ?? 0}
                            {clock}
                            label={fr.modes.quiz.timeLeft}
                            ring
                        />
                    </span>
                    <span class="time-up" class:shown={locked && everybodyAnswered}
                        >{fr.modes.quiz.allAnswered}</span
                    >
                    <span class="time-up" class:shown={locked && !everybodyAnswered}
                        >{fr.modes.quiz.timeUp}</span
                    >
                </p>
            {/if}
        </div>
    </header>
    {#if image && !fullScreen && view.text !== null}
        {@const src = image}
        <img {src} alt={fr.modes.quiz.display.imageLabel} onerror={() => imageFailed(src)} />
    {/if}
    <div class="question" class:long={longQuestion}>
        {#if view.text === null}
            <!-- The game master reads the question out first: it shows right after. -->
            <p class="upcoming">
                {fill(fr.modes.quiz.display.upcoming, { number: view.questionNumber })}
            </p>
        {:else}
            <h1>{view.text}</h1>
        {/if}
    </div>
    <ol class="choices" class:long={longChoices} aria-label={fr.modes.quiz.choicesLabel}>
        <!-- Every choice from the start, those not shown yet hidden in their room: nothing moves on
             screen as they show one by one. -->
        {#each view.choices as choice, index (choice.letter)}
            {@const correct = view.reveal?.correctChoice === choice.letter}
            {@const hidden = index >= view.shownChoiceCount}
            <li
                class:hidden-choice={hidden}
                aria-hidden={hidden}
                class:correct
                class:wrong={view.reveal !== null && !correct}
                style:--choice-color={choiceColor(choice.letter)}
            >
                <div class="choice">
                    <!-- The letter and the shape of the choice, on a badge of their own. -->
                    <span class="badge">
                        <ChoiceMarker letter={choice.letter} color="var(--color-ink)" />
                    </span>
                    <span class="text">{choice.text}</span>
                    {#if correct}
                        <span class="mark"><CorrectMark /></span>
                    {/if}
                </div>
                {#if view.reveal !== null}
                    {@const players = chosenBy(choice.letter)}
                    <div class="chosen-by">
                        <span class="count"
                            >{countText(fr.modes.quiz.choiceAnswers, players.length)}</span
                        >
                        {#if players.length > 0}
                            <ul
                                class="nicknames"
                                aria-label={fill(fr.modes.quiz.display.choicePlayersLabel, {
                                    letter: choice.letter,
                                })}
                            >
                                {#each players as player (player.playerId)}
                                    <!-- Plain text interpolation: Svelte escapes it, so a nickname is never read as HTML. -->
                                    <li>{player.nickname}</li>
                                {/each}
                            </ul>
                        {/if}
                    </div>
                {/if}
            </li>
        {/each}
    </ol>
    {#if unanswered.length > 0}
        <div class="unanswered">
            <span class="count">{fr.modes.quiz.display.unanswered}</span>
            <ul class="nicknames" aria-label={fr.modes.quiz.display.unanswered}>
                {#each unanswered as player (player.playerId)}
                    <li>{player.nickname}</li>
                {/each}
            </ul>
        </div>
    {/if}
</main>

<!-- Over the question, which is out of reach meanwhile. -->
{#if fullScreen && image}
    {@const src = image}
    <FullScreenImage
        {src}
        alt={fr.modes.quiz.display.imageLabel}
        onerror={() => imageFailed(src)}
        children={view.answersCloseAt !== null || locked ? vital : undefined}
    />
{/if}

{#snippet vital()}
    {#if view.answersCloseAt !== null}
        <Countdown closeAt={view.answersCloseAt} {clock} label={fr.modes.quiz.timeLeft} />
    {:else if locked}
        {everybodyAnswered ? fr.modes.quiz.allAnswered : fr.modes.quiz.timeUp}
    {/if}
{/snippet}

<style>
    /* Read from 3 m on a 1080p TV, without scrolling: a question of 200 characters, its image
       and four choices of 80 characters fit at once. TVs may crop their edges (overscan):
       nothing essential within 5% of any border. */
    main {
        display: flex;
        flex-direction: column;
        gap: calc(18 * var(--u));
        height: 100vh;
        padding: 6vh 6vw;
        overflow: hidden;
    }

    header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: calc(20 * var(--u));
    }

    h1,
    p {
        margin: 0;
    }

    .round {
        min-width: 0;
        padding: calc(5 * var(--u)) calc(16 * var(--u));
        border: var(--card-line) solid var(--color-line);
        border-radius: 999px;
        background: var(--gold);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
        font-size: calc(19 * var(--u));
        font-weight: 800;
        overflow-wrap: anywhere;
    }

    .status {
        display: flex;
        flex: none;
        align-items: center;
        gap: calc(12 * var(--u));
        font-size: calc(17 * var(--u));
    }

    .answered,
    .answers-end > *:not(.shown) {
        visibility: hidden;
    }

    .answered.shown {
        visibility: visible;
    }

    /* Wide enough for two-digit counts, so that it keeps its width as the answers come. */
    .answered {
        min-width: 12em;
        font-variant-numeric: tabular-nums;
        text-align: center;
    }

    .answers-end {
        display: grid;
        justify-items: end;
        align-items: center;
    }

    .answers-end > * {
        grid-area: 1 / 1;
    }

    .progress,
    .time-up {
        padding: calc(5 * var(--u)) calc(14 * var(--u));
        border: var(--card-line) solid var(--color-line);
        border-radius: 999px;
        background: var(--color-surface);
        font-weight: 800;
    }

    .time-up {
        background: var(--gold);
        color: var(--color-ink);
    }

    .answered {
        padding: calc(8 * var(--u)) calc(14 * var(--u));
        border-radius: 999px;
        background: var(--color-night);
        color: var(--color-text);
        font-weight: 700;
    }

    /* The seconds left, readable from the back of the room. */
    .answers-end .countdown {
        font-size: calc(26 * var(--u));
    }

    .question {
        display: flex;
        flex: 1 1 auto;
        align-items: center;
        gap: 3vw;
        min-height: 0;
        padding: calc(20 * var(--u)) calc(30 * var(--u));
        border: var(--card-line) solid var(--color-line);
        border-radius: calc(26 * var(--u));
        background: var(--color-surface);
        box-shadow: var(--shadow-raised);
    }

    .upcoming {
        flex: 1 1 0;
        color: var(--color-on-surface-muted);
        font-size: calc(48 * var(--u));
        font-weight: 800;
        text-align: center;
    }

    img {
        width: 100%;
        height: 100%;
        min-height: 0;
        border-radius: calc(14 * var(--u));
        object-fit: contain;
    }

    /* An illustrated question gives its image the left third of the screen, as large as it
       fits, and keeps the question and its choices on the right. */
    .illustrated {
        display: grid;
        grid-template: auto minmax(0, 1fr) auto / 1fr 2fr;
        column-gap: 3vw;
    }

    .illustrated header {
        grid-column: 1 / -1;
    }

    .illustrated img {
        grid-area: 2 / 1 / 4 / 2;
    }

    .illustrated .question,
    .illustrated .choices {
        grid-column: 2;
    }

    /* Long texts on two thirds of the width: a smaller type, still readable from 3 m. */
    .illustrated .long h1 {
        font-size: calc(17 * var(--u));
    }

    .illustrated .choices {
        grid-template-columns: 1fr;
        gap: calc(10 * var(--u));
    }

    .illustrated .choices > li {
        padding-block: calc(6 * var(--u));
    }

    .illustrated .choices.long {
        font-size: calc(16 * var(--u));
    }

    h1 {
        flex: 1 1 0;
        font-size: calc(38 * var(--u));
        font-weight: 800;
        line-height: 1.1;
        letter-spacing: -0.02em;
        overflow-wrap: anywhere;
        text-wrap: pretty;
    }

    .question.long {
        padding: calc(10 * var(--u)) calc(20 * var(--u));
    }

    .long h1 {
        font-size: calc(26 * var(--u));
        line-height: 1.2;
    }

    .choices {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: calc(14 * var(--u)) calc(18 * var(--u));
        margin: 0;
        padding: 0;
        font-size: calc(26 * var(--u));
        list-style: none;
    }

    .choices.long {
        font-size: calc(20 * var(--u));
    }

    .choices > li {
        display: flex;
        flex-direction: column;
        gap: 1vh;
        padding: calc(10 * var(--u)) calc(16 * var(--u));
        border: var(--card-line) solid var(--color-line);
        border-radius: calc(18 * var(--u));
        background: var(--choice-color);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
        font-weight: 800;
        line-height: 1.2;
    }

    .choice {
        display: flex;
        align-items: center;
        gap: calc(14 * var(--u));
    }

    .badge {
        display: flex;
        flex: none;
        padding: calc(4 * var(--u)) calc(10 * var(--u)) calc(4 * var(--u)) calc(8 * var(--u));
        border: calc(2.5 * var(--u)) solid var(--color-line);
        border-radius: calc(12 * var(--u));
        background: var(--color-champagne);
        color: var(--color-ink);
        font-size: calc(22 * var(--u));
    }

    .text {
        min-width: 0;
        overflow-wrap: anywhere;
    }

    .hidden-choice {
        visibility: hidden;
    }

    /* The question, then each choice, shows as the game master reads it out. */
    @media (prefers-reduced-motion: no-preference) {
        h1,
        img,
        /* A hidden choice is already there: it fades in as it shows. */
        .choices > li:not(.hidden-choice) {
            animation: appear 0.4s ease-out;
        }
    }

    /* The correct choice, the moment it is revealed. */
    @media (prefers-reduced-motion: no-preference) {
        .choices > li.correct {
            animation: reveal-highlight 0.6s ease-out;
        }
    }

    /* A fade alone: nothing moves, so that nothing ever crosses the edges of the screen. */
    @keyframes appear {
        from {
            opacity: 0;
        }
    }

    /* Once revealed, the question has been read: it makes room for the nicknames, and each
       choice takes the whole width, its text on the left, who chose it on the right. A question
       of 200 characters, four choices of 80 and 20 nicknames of 16 under the same choice fit. */
    .revealed {
        gap: calc(11 * var(--u));
    }

    .revealed .question {
        flex: none;
        margin: calc(2 * var(--u)) 0 calc(4 * var(--u));
        padding: 0;
        border: none;
        background: none;
        box-shadow: none;
        color: var(--color-text);
    }

    .revealed h1 {
        font-size: calc(24 * var(--u));
        line-height: 1.15;
    }

    .revealed .choices {
        grid-template-columns: 1fr;
        gap: calc(11 * var(--u));
    }

    .revealed .choices > li {
        flex-direction: row;
        align-items: flex-start;
        gap: calc(18 * var(--u));
        padding: calc(8 * var(--u)) calc(14 * var(--u));
        border-radius: calc(16 * var(--u));
        background: var(--color-night);
        box-shadow: none;
        color: var(--color-text);
    }

    .revealed .choice {
        flex: 0 0 34%;
        flex-wrap: wrap;
        gap: calc(4 * var(--u)) calc(10 * var(--u));
        font-size: calc(20 * var(--u));
        line-height: 1.15;
    }

    .revealed .badge {
        padding: calc(2 * var(--u)) calc(9 * var(--u)) calc(2 * var(--u)) calc(7 * var(--u));
        border-radius: calc(10 * var(--u));
        background: var(--choice-color);
        font-size: inherit;
    }

    .revealed .text {
        flex: 1 1 0;
    }

    /* On a line of its own, so that the text of the correct choice keeps its width. */
    .mark {
        flex-basis: 100%;
        font-size: calc(15 * var(--u));
    }

    /* The correct choice stands out by an icon, a label, a gold card and its light; the others
       stay on a dark card, readable from the back of the room. */
    .revealed .choices > li.correct {
        background: var(--gold);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
    }

    /* The count, then the nicknames below it, over the whole width left: 20 nicknames of 16
       characters fit under a single choice at a size readable from 3 m. */
    .chosen-by {
        display: flex;
        flex: 1 1 0;
        flex-direction: column;
        gap: calc(4 * var(--u));
        min-width: 0;
        font-size: calc(17 * var(--u));
        line-height: 1.1;
    }

    .count {
        font-weight: 700;
    }

    .nicknames {
        display: flex;
        flex-wrap: wrap;
        gap: calc(5 * var(--u));
        margin: 0;
        padding: 0;
        list-style: none;
    }

    .nicknames li {
        min-width: 0;
        padding: 0 calc(7 * var(--u));
        border: calc(2 * var(--u)) solid var(--color-line);
        border-radius: calc(8 * var(--u));
        background: var(--color-white);
        color: var(--color-ink);
        font-weight: 800;
        overflow-wrap: anywhere;
    }

    .unanswered {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        gap: calc(10 * var(--u));
        padding: 0 calc(14 * var(--u));
        color: var(--color-text);
        font-size: calc(17 * var(--u));
        line-height: 1.1;
    }

    .unanswered .nicknames li {
        background: var(--color-night);
        color: var(--color-text);
    }

    /* Thinner outlines, and those of the nicknames drawn inside them, taking no room. */
    .crowded {
        --card-line: calc(1.5 * var(--u));
        gap: 1vh;
    }

    .crowded .question {
        margin: 0;
    }

    .crowded h1 {
        font-size: calc(18 * var(--u));
    }

    .crowded .progress,
    .crowded .round {
        padding-block: calc(2 * var(--u));
    }

    .crowded .choice,
    .crowded .chosen-by,
    .crowded .unanswered {
        font-size: calc(15.2 * var(--u));
    }

    .crowded .choices {
        gap: 1vh;
    }

    .crowded .choices > li {
        padding: calc(3 * var(--u)) calc(12 * var(--u));
    }

    .crowded .nicknames {
        gap: 0.4vh 0.6vw;
        line-height: 1;
    }

    .crowded .nicknames li {
        padding: calc(1 * var(--u)) calc(5 * var(--u));
        border: none;
        outline: calc(1.5 * var(--u)) solid var(--color-line);
        outline-offset: calc(-1.5 * var(--u));
    }
</style>
