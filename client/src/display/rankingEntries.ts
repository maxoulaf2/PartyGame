import type { DisplaySnapshot } from '../shared/contracts';
import { fr } from '../shared/i18n/fr';
import { formatMultiplier } from '../shared/i18n/numberText';

/** A row of a ranking of the TV screen: a player, or a team with its members. */
export interface RankingEntry {
    readonly id: string;
    readonly name: string;
    readonly isConnected: boolean;
    readonly rank: number;
    readonly score: number;
    readonly previousRank: number | null;
    /** Of a team only. */
    readonly team: { readonly color: number; readonly detail: string } | null;
}

/** The ranking the server sent: the teams when there are some, else the players, in its order. */
export function rankingEntries(
    snapshot: Pick<DisplaySnapshot, 'ranking' | 'teamRanking'>,
): RankingEntry[] {
    if (snapshot.teamRanking.length === 0) {
        return snapshot.ranking.map((player) => ({ ...player, name: player.nickname, team: null }));
    }
    return snapshot.teamRanking.map((team) => {
        const members = team.members.join(fr.teams.separator);
        return {
            ...team,
            // A team stays as long as the game: only phones come and go.
            isConnected: true,
            team: {
                color: team.color,
                detail:
                    team.multiplier === 1
                        ? members
                        : `${members} · ${formatMultiplier(team.multiplier)}`,
            },
        };
    });
}
