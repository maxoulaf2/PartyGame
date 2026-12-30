import type {
    JoinRefusal,
    PlayerRoundIntent,
    PlayerSnapshot,
    RecoverSessionRefusal,
    TeamId,
} from '../contracts';
import type { CodeStorage } from './codeStorage';
import type { GameConnection, IntentOutcome } from './gameHub';
import { IntentQueue } from './intentQueue.svelte';
import type { SnapshotStore } from './snapshotStore.svelte';

/** What became of a nickname the player submitted: joined, refused by the server, or not sent. */
export type JoinOutcome = 'joined' | 'unreachable' | JoinRefusal;

/** What became of a reconnection code the player typed: recognized, refused, or not sent. */
export type RecoverOutcome = 'recognized' | 'unreachable' | RecoverSessionRefusal;

/**
 * Where the phone stands:
 * - `registering`: the player has no token, or the server no longer knows it: the form is shown;
 * - `resuming`: a token is kept, and the server has not recognized it yet;
 * - `joined`: the server registered or recognized the player and sends their snapshots.
 */
export type PlayerStatus = 'registering' | 'resuming' | 'joined';

/**
 * The identity of a phone. The player picks a nickname once, the server registers them and
 * answers a token, kept on the phone with the nickname. At every connection afterwards, including
 * after a reload, a sleep or a lost network, the phone presents the token to be recognized as the
 * same player. Snapshots go to `store`; the server sends them once the player is identified.
 *
 * What the player does in a round goes through a queue kept with the token: an intent whose
 * acknowledgment the connection lost is sent again once the player is identified anew, even
 * after a reload.
 */
export class PlayerSession {
    #status = $state<PlayerStatus>('registering');
    #connected = $state(false);
    #gamePending = $state(false);
    // The token was refused while the game was pending: presented again once it no longer is.
    #awaitingGame = false;

    readonly #store: SnapshotStore<PlayerSnapshot>;
    readonly #token: CodeStorage;
    readonly #nickname: CodeStorage;
    readonly #intents: IntentQueue;
    readonly #connection: GameConnection;

    constructor(
        store: SnapshotStore<PlayerSnapshot>,
        token: CodeStorage,
        nickname: CodeStorage,
        intents: CodeStorage,
        connection: GameConnection,
    ) {
        this.#store = store;
        this.#token = token;
        this.#nickname = nickname;
        this.#intents = new IntentQueue(intents);
        this.#connection = connection;
        const kept = token.load();
        // A kept token is presented without showing the form, which would only flash.
        this.#status = kept === null ? 'registering' : 'resuming';
        if (kept !== null) {
            this.#intents.restore(kept);
        }
    }

    get status(): PlayerStatus {
        return this.#status;
    }

    /** Whether the server registered or recognized this phone as a player. */
    get joined(): boolean {
        return this.#status === 'joined';
    }

    /**
     * Whether the server, restarted, waits for the game master to resume the game or start a new
     * one: the phone neither registers nor shows the game meanwhile.
     */
    get gamePending(): boolean {
        return this.#gamePending;
    }

    /** Whether the server can be reached: a nickname cannot be submitted until it can. */
    get connected(): boolean {
        return this.#connected;
    }

    /**
     * Whether the page shows the state of the server since the connection was last established:
     * connected, and either on the form, which waits for no snapshot, or with a fresh snapshot.
     */
    get synchronized(): boolean {
        return this.#connected && (this.#status === 'registering' || this.#store.fresh);
    }

    /**
     * The intents of the player sent and not acknowledged yet, oldest first: the page shows them
     * as pending until the snapshot that follows their acknowledgment.
     */
    get pendingIntents(): readonly PlayerRoundIntent[] {
        return this.#intents.pending;
    }

    /** The last nickname this phone joined with, to fill the form again, or an empty string. */
    get rememberedNickname(): string {
        return this.#nickname.load() ?? '';
    }

    /** Connects to the server and presents the kept token, if any. Returns a function that disconnects. */
    start(): () => void {
        // Before any answer of the server: it welcomes each connection first.
        const unsubscribeWelcome = this.#connection.on('ReceiveWelcome', ({ gamePending }) => {
            this.#gamePending = gamePending;
            const token = this.#token.load();
            if (!gamePending && this.#awaitingGame && token !== null) {
                this.#awaitingGame = false;
                void this.#resume(token);
            }
        });
        // The game master removed the player from the lobby: the token is no longer valid.
        const unsubscribeRemoved = this.#connection.on('ReceivePlayerRemoved', () =>
            this.#forget(),
        );
        const unsubscribe = this.#connection.on('ReceivePlayerSnapshot', (snapshot) => {
            // The game master may rename the player: the form is filled with the current nickname.
            if (this.#store.accept(snapshot)) {
                this.#nickname.save(snapshot.nickname);
            }
        });
        this.#connection.onReconnecting(() => {
            this.#connected = false;
            this.#intents.close();
            this.#store.markStale();
        });
        this.#connection.onReconnected(() => this.#onConnected());
        this.#connection
            .start()
            .then(() => this.#onConnected())
            // Only a stop ends the attempts: nothing left to show.
            .catch(() => {});

        return () => {
            unsubscribeWelcome();
            unsubscribeRemoved();
            unsubscribe();
            this.#intents.close();
            this.#connection.stop().catch(() => {});
        };
    }

    /** Sends the nickname the player typed. The server alone decides whether it is valid and free. */
    async join(nickname: string): Promise<JoinOutcome> {
        if (!this.#connected || this.#status !== 'registering' || this.#gamePending) {
            return 'unreachable';
        }

        let result;
        try {
            result = await this.#connection.invoke('JoinGame', { nickname });
        } catch {
            return 'unreachable';
        }

        if (result.refusal !== null) {
            return result.refusal;
        }
        if (result.token === null) {
            // A registration without a token could never be resumed: treat it as a failure.
            return 'JoinFailed';
        }

        this.#token.save(result.token);
        this.#nickname.save(nickname.trim());
        // A new token: its intents are numbered from 1.
        this.#intents.reset(result.token);
        this.#identified();
        return 'joined';
    }

    /**
     * Sends the reconnection code the game master read to the player, from another phone or
     * browser, or after the token was lost. Once recognized, the phone keeps the token of the
     * player, and resumes their session with it like after any reconnection.
     */
    async recover(code: string): Promise<RecoverOutcome> {
        if (!this.#connected || this.#status !== 'registering' || this.#gamePending) {
            return 'unreachable';
        }

        let result;
        try {
            result = await this.#connection.invoke('RecoverSession', { code });
        } catch {
            return 'unreachable';
        }

        if (result.refusal !== null) {
            return result.refusal;
        }
        if (result.token === null) {
            return 'CodeUnknown';
        }

        this.#token.save(result.token);
        // The intents of the player go on from the last one the server handled, whichever phone
        // sent it: numbered from 1, they would be ignored as already handled.
        this.#intents.reset(result.token, result.lastClientSeq);
        this.#status = 'resuming';
        void this.#resume(result.token);
        return 'recognized';
    }

    /**
     * Sends what the player does in the round in progress to its game mode, at once or as soon as
     * the player is identified again. The server alone decides whether it is accepted; the
     * outcome reaches the phone through the next snapshot.
     */
    sendRoundIntent(intent: PlayerRoundIntent): void {
        // Before registering, the server would not know whom the intent comes from.
        if (this.#status === 'registering') {
            return;
        }
        this.#intents.enqueue(intent);
    }

    /**
     * Joins a team. The server alone decides whether the player may; the team reaches the phone
     * through the next snapshot. Naming the current one, the request never undoes a move of the
     * game master meanwhile. Not kept for a reconnection: the player sees no team changed, and
     * taps again.
     */
    async chooseTeam(teamId: TeamId): Promise<IntentOutcome> {
        const snapshot = this.#store.current;
        if (!this.synchronized || this.#status !== 'joined' || snapshot === null) {
            return 'unreachable';
        }
        try {
            await this.#connection.invoke('ChooseTeam', {
                currentTeamId: snapshot.teamId,
                teamId,
            });
            return 'sent';
        } catch {
            return 'unreachable';
        }
    }

    #onConnected(): void {
        this.#connected = true;
        this.#awaitingGame = false;
        const token = this.#token.load();
        if (token !== null) {
            void this.#resume(token);
        }
    }

    async #resume(token: string): Promise<void> {
        let refusal;
        try {
            ({ refusal } = await this.#connection.invoke('ResumeSession', { token }));
        } catch {
            // The connection dropped meanwhile: the token is presented again when it is back.
            return;
        }

        if (refusal === null) {
            this.#identified();
        } else if (refusal === 'SessionUnknown') {
            // A restarted server or an old evening: the player registers again.
            this.#forget();
        } else if (refusal === 'GamePending') {
            // Kept: the game master may resume the game it belongs to. Presented again once they
            // decide, at once if the welcome that tells it came first.
            this.#awaitingGame = true;
            if (!this.#gamePending) {
                this.#awaitingGame = false;
                void this.#resume(token);
            }
        }
        // Any other refusal is transient: the token is presented again at the next connection.
    }

    /**
     * The server no longer knows the token: the player registers again, nickname filled, and the
     * intents of the old token are lost with it.
     */
    #forget(): void {
        this.#token.clear();
        this.#intents.clear();
        this.#status = 'registering';
    }

    /**
     * The connection now acts for the player: the intents left pending, by a lost connection or a
     * reload, leave first, in order.
     */
    #identified(): void {
        this.#status = 'joined';
        this.#intents.open(async (envelope) => {
            await this.#connection.invoke('SendRoundIntent', envelope);
        });
    }
}
