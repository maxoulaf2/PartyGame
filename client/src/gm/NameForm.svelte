<script lang="ts">
    import { untrack } from 'svelte';
    import { fr } from '../shared/i18n/fr';
    import { checkNickname } from '../shared/nickname';

    interface Props {
        /** Identifies the field, one form per thing named. */
        id: string;
        label: string;
        /** The current name, or an empty string for something new. */
        name: string;
        /** What the obvious problems of a name are called, flagged before sending. */
        problems: { readonly tooLong: string; readonly invalidCharacters: string };
        /**
         * Sends the name. Resolves to null once accepted, else to the problem to show, or to an
         * empty string when the connection indicator shows it.
         */
        send: (name: string) => Promise<string | null>;
        /** Whether the page is synchronized with the server: everything is disabled otherwise. */
        interactive: boolean;
        /** Called once the name is accepted, or the form cancelled. */
        onclose: () => void;
    }

    let { id, label, name, problems, send, interactive, onclose }: Props = $props();

    // Filled once with the current name, then the game master's to edit: a snapshot arriving
    // meanwhile, or a lost connection, never wipes what was typed.
    let typed = $state(untrack(() => name));
    let sending = $state(false);
    // The refusal of the server, shown while the field still holds the name it refused.
    let refused = $state<{ name: string; message: string } | null>(null);
    let input: HTMLInputElement | undefined = $state();

    $effect(() => {
        input?.focus();
        input?.select();
    });

    // Every name follows the rules of the nicknames.
    const problem = $derived(checkNickname(typed));
    const canSubmit = $derived(interactive && !sending && problem === null);
    const message = $derived(
        problem === 'tooLong' || problem === 'invalidCharacters'
            ? problems[problem]
            : refused?.name === typed
              ? refused.message
              : null,
    );

    async function submit(event: SubmitEvent) {
        event.preventDefault();
        if (!canSubmit) {
            return;
        }
        sending = true;
        const sent = typed;
        const outcome = await send(sent);
        sending = false;
        if (outcome === null) {
            onclose();
            return;
        }
        // A lost connection is for the connection indicator to show, not the field.
        refused = outcome === '' ? null : { name: sent, message: outcome };
        if (refused !== null) {
            input?.focus();
        }
    }

    function cancel(event: KeyboardEvent) {
        if (event.key === 'Escape') {
            onclose();
        }
    }
</script>

<form onsubmit={submit} novalidate>
    <label for={id}>{label}</label>
    <input
        {id}
        bind:this={input}
        bind:value={typed}
        onkeydown={cancel}
        type="text"
        autocomplete="off"
        autocapitalize="words"
        spellcheck="false"
        enterkeyhint="done"
        disabled={!interactive}
        aria-invalid={message !== null}
        aria-describedby={message ? `${id}-problem` : undefined}
    />
    {#if message}
        <p id="{id}-problem" class="problem" role="alert">{message}</p>
    {/if}
    <div class="actions">
        <button type="button" class="secondary" onclick={onclose}>{fr.gm.rename.cancel}</button>
        <button type="submit" disabled={!canSubmit}>{fr.gm.rename.submit}</button>
    </div>
</form>

<style>
    form {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
    }

    label {
        color: var(--color-text-muted);
        overflow-wrap: anywhere;
    }

    input,
    button {
        min-height: var(--touch-target-min);
        border-radius: var(--radius);
        font: inherit;
    }

    input {
        padding: 0 var(--space-m);
        border: 2px solid var(--color-text-muted);
        background: var(--color-bg);
        color: var(--color-text);
        /* At least 16 px: Safari on iOS zooms into a smaller field when it gets the focus. */
        font-size: 1.25rem;
    }

    input:disabled {
        opacity: 0.6;
    }

    input:focus-visible {
        border-color: var(--color-accent);
        outline: none;
    }

    .problem {
        margin: 0;
        color: var(--color-accent);
        font-weight: 700;
    }

    .actions {
        display: flex;
        gap: var(--space-s);
    }

    button {
        flex: 1;
        padding: 0 var(--space-m);
        border: none;
        background: var(--color-accent);
        color: var(--color-bg);
        font-weight: 700;
        cursor: pointer;
    }

    .secondary {
        border: 2px solid var(--color-text-muted);
        background: transparent;
        color: var(--color-text);
    }

    button:disabled {
        opacity: 0.4;
        cursor: default;
    }
</style>
