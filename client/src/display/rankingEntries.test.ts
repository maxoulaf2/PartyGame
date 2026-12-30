import { describe, expect, it } from 'vitest';
import type { PlayerId, TeamId } from '../shared/contracts';
import { rankingEntries } from './rankingEntries';

const player = {
    id: 'p1' as PlayerId,
    nickname: 'Zoé',
    isConnected: false,
    rank: 1,
    isTied: false,
    score: 10,
    previousRank: null,
};
const team = {
    id: 't1' as TeamId,
    name: 'Rennes',
    color: 2,
    members: ['Zoé', 'Max'],
    multiplier: 1.5,
    rank: 1,
    isTied: false,
    score: 30,
    previousRank: 2,
};

describe('rankingEntries', () => {
    it('shows the players when there is no team', () => {
        expect(rankingEntries({ ranking: [player], teamRanking: [] })).toMatchObject([
            { id: 'p1', name: 'Zoé', isConnected: false, team: null },
        ]);
    });

    it('shows the teams with their members, and the multiplier of the smaller ones', () => {
        const entries = rankingEntries({
            ranking: [],
            teamRanking: [team, { ...team, id: 't2' as TeamId, multiplier: 1 }],
        });

        expect(entries.map((entry) => entry.team?.detail)).toEqual(['Zoé, Max · ×1,5', 'Zoé, Max']);
        expect(entries[0]).toMatchObject({ name: 'Rennes', isConnected: true, previousRank: 2 });
    });
});
