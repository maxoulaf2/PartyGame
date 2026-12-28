import { fill } from './fill';
import { fr } from './fr';
import { formatNumber } from './numberText';

/** The players who answer in turn after the one who has the hand: « Ensuite : Zoé, puis Max ». */
export function queueText(queue: readonly string[]): string {
    return fill(fr.buzzerQueue.next, { nicknames: queue.join(fr.buzzerQueue.separator) });
}

/** On the phone of a player of the queue: their turn, from 2, and who has the hand. */
export function queueRankText(rank: number, nickname: string): string {
    return fill(fr.buzzerQueue.rank, { rank: formatNumber(rank), nickname });
}
