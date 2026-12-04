import { noticeSeparator } from "./notice-text.ts";

/** Notices split into the ones one hook message can carry and the ones that wait for the next. */
export type FittedNotices = {
  readonly delivered: readonly string[];
  readonly waiting: readonly string[];
};

const lineSeparator = "\n";
const cutMarker = "The rest of this list didn't fit in this message.";
/** Sources keep at least this share of a message. A longer companion notice waits for the next message. */
const minimumSourceShare = 0.5;

/** Cut a notice at a line end, so it fits together with the line that says it was cut. */
function cutNotice(notice: string, budget: number): string {
  const room = budget - cutMarker.length - lineSeparator.length;
  if (room <= 0) {
    return notice.slice(0, Math.max(budget, 0));
  }
  const lineEnd = notice.lastIndexOf(lineSeparator, room);
  return `${notice.slice(0, lineEnd > 0 ? lineEnd : room)}${lineSeparator}${cutMarker}`;
}

/**
 * Keep one hook message within `budget` characters, because a harness drops or
 * replaces a longer one. Notices go out whole and in order while they fit, and
 * the rest wait. A first notice that is too long by itself is cut.
 */
export function fitNotices(notices: readonly string[], budget: number): FittedNotices {
  const present = notices.filter((notice) => notice !== "");
  let length = 0;
  let count = 0;
  for (const notice of present) {
    const added = notice.length + (count === 0 ? 0 : noticeSeparator.length);
    if (length + added > budget) {
      break;
    }
    length += added;
    count += 1;
  }
  const [first, ...rest] = present;
  if (count === 0 && first !== undefined) {
    return { delivered: [cutNotice(first, budget)], waiting: rest };
  }
  return { delivered: present.slice(0, count), waiting: present.slice(count) };
}

/** The budget left for packed sources when a companion notice shares their message. */
export function budgetBeside(budget: number, companion: string): number {
  const left = companion === "" ? budget : budget - companion.length - noticeSeparator.length;
  return left < budget * minimumSourceShare ? budget : left;
}
