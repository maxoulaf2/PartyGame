import { describe, expect, it } from 'vitest';
import type { TeamId } from '../contracts';
import { playerNamer, teamSizeText } from './teamText';

describe('teamSizeText', () => {
    it('tells the multiplier of the smaller teams only', () => {
        expect(teamSizeText({ members: ['Zoé', 'Max'], multiplier: 1 })).toBe('2 joueurs');
        expect(teamSizeText({ members: ['Zoé'], multiplier: 1.25 })).toBe('1 joueur, ×1,25');
        expect(teamSizeText({ members: [], multiplier: 4 })).toBe('Aucun joueur');
    });
});

describe('playerNamer', () => {
    it('adds the team of the player, if any', () => {
        const nameOf = playerNamer(
            [
                { nickname: 'Zoé', teamId: 'a' as TeamId },
                { nickname: 'Max', teamId: null },
            ],
            [{ id: 'a' as TeamId, name: 'Les $& Rennes' }],
        );

        expect(nameOf('Zoé')).toBe('Zoé (Les $& Rennes)');
        expect(nameOf('Max')).toBe('Max');
        expect(nameOf('Inconnue')).toBe('Inconnue');
    });
});
