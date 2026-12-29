import assert from "node:assert/strict";
import { test } from "node:test";
import { budgetBeside, fitNotices } from "../fit-notices.ts";
import { joinNotices, noticeSeparator } from "../notice-text.ts";

const first = "a".repeat(40);
const second = "b".repeat(40);
const third = "c".repeat(40);
const roomForTwo = first.length + noticeSeparator.length + second.length;
const pathLine = "- .agents/memory/source.md";
const longList = ["These sources were released:", ...Array.from({ length: 50 }, () => pathLine)].join("\n");
const listBudget = 400;
const budget = 1000;

test("notices go out whole and in order while they fit, and the rest wait", () => {
  const fitted = fitNotices([first, "", second, third], roomForTwo);
  assert.deepEqual(fitted, { delivered: [first, second], waiting: [third] });
  assert.ok(joinNotices(fitted.delivered).length <= roomForTwo);
  assert.deepEqual(fitNotices([first, second, third], budget), { delivered: [first, second, third], waiting: [] });
});

test("a first notice that is too long by itself is cut at a line end and says so", () => {
  const fitted = fitNotices([longList, second], listBudget);
  const [cut] = fitted.delivered;
  assert.ok(cut !== undefined && cut.length <= listBudget);
  assert.ok(
    cut
      .split("\n")
      .slice(1, -1)
      .every((line) => line === pathLine),
  );
  assert.notEqual(cut.split("\n").at(-1), pathLine);
  assert.deepEqual(fitted.waiting, [second]);
});

test("a message counts bytes, so text in other scripts stays within a harness's limit", () => {
  const rules = "规则".repeat(20);
  const roomForTheirCharacters = first.length + noticeSeparator.length + rules.length;
  assert.deepEqual(fitNotices([first, rules], roomForTheirCharacters), { delivered: [first], waiting: [rules] });
});

test("a notice with almost no room left waits instead of being cut", () => {
  assert.deepEqual(fitNotices([longList], first.length), { delivered: [], waiting: [longList] });
});

test("no notices give nothing to deliver", () => {
  assert.deepEqual(fitNotices(["", ""], budget), { delivered: [], waiting: [] });
});

test("a short companion notice leaves the rest of the message to the sources, and a long one waits", () => {
  assert.equal(budgetBeside(budget, ""), budget);
  assert.equal(budgetBeside(budget, first), budget - first.length - noticeSeparator.length);
  assert.equal(budgetBeside(budget, "x".repeat(budget)), budget);
});
