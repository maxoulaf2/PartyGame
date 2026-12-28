import { describe, expect, it } from 'vitest';
import { queueRankText, queueText } from './queueText';

describe('queueText', () => {
    it('lists the players in their turn', () => {
        expect(queueText(['Zoé', 'Max'])).toBe('Ensuite : Zoé, puis Max');
    });

    it('writes the rank of a player of the queue', () => {
        expect(queueRankText(2, 'Léa')).toBe('Tu es 2e : Léa a la main');
    });
});
