import { messageSize } from "./message-size.ts";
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

/** With less room than this, a cut notice would say too little, so it waits. */
const smallestCut = 200;

/** Cut a notice at a line end, so it fits together with the line that says it was cut. */
function cutNotice(notice: string, budget: number): string {
  const kept: string[] = [];
  let size = messageSize(cutMarker);
  for (const line of notice.split(lineSeparator)) {
    size += messageSize(line + lineSeparator);
    if (size > budget) {
      break;
    }
    kept.push(line);
  }
  return [...kept, cutMarker].join(lineSeparator);
}

/**
 * Keep one hook message within `budget` bytes, because a harness drops or
 * replaces a longer one. Notices go out whole and in order while they fit, and
 * the rest wait. A first notice that is too long by itself is cut.
 */
export function fitNotices(notices: readonly string[], budget: number): FittedNotices {
  const present = notices.filter((notice) => notice !== "");
  let size = 0;
  let count = 0;
  for (const notice of present) {
    const added = messageSize(count === 0 ? notice : noticeSeparator + notice);
    if (size + added > budget) {
      break;
    }
    size += added;
    count += 1;
  }
  const [first, ...rest] = present;
  if (count === 0 && first !== undefined && budget >= smallestCut) {
    return { delivered: [cutNotice(first, budget)], waiting: rest };
  }
  return { delivered: present.slice(0, count), waiting: present.slice(count) };
}

/** The budget left for packed sources when a companion notice shares their message. */
export function budgetBeside(budget: number, companion: string): number {
  const left = companion === "" ? budget : budget - messageSize(companion + noticeSeparator);
  return left < budget * minimumSourceShare ? budget : left;
}
