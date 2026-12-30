import type { DisplayPlayer, TeamInfo } from '../contracts';
import { countText } from './countText';
import { fill } from './fill';
import { fr } from './fr';
import { formatMultiplier } from './numberText';

/**
 * The size of a team, and what multiplies its points when it is smaller than another one: « 4
 * joueurs, ×1,25 ».
 */
export function teamSizeText(team: Pick<TeamInfo, 'members' | 'multiplier'>): string {
    const size = countText(fr.teams.size, team.members.length);
    // Without anybody, a team has no points to multiply.
    return team.members.length === 0 || team.multiplier === 1
        ? size
        : `${size}, ${formatMultiplier(team.multiplier)}`;
}

/** Names a player with their team, « Zoé (Les Rennes) », or alone when they play in none. */
export function playerNamer(
    players: readonly Pick<DisplayPlayer, 'nickname' | 'teamId'>[],
    teams: readonly Pick<TeamInfo, 'id' | 'name'>[],
): (nickname: string) => string {
    return (nickname) => {
        // The server keeps every nickname unique.
        const teamId = players.find((player) => player.nickname === nickname)?.teamId ?? null;
        const team = teams.find((t) => t.id === teamId);
        return team ? fill(fr.teams.player, { nickname, team: team.name }) : nickname;
    };
}
