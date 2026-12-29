// A small stand-in for the open-forge CLI, started by the hook tests through PATH.
// It answers from the files of the workspace it runs in, in the CLI's JSON form, and logs each start.
import { appendFileSync, existsSync, readFileSync } from "node:fs";
import { join } from "node:path";

const startup = ["AGENTS.md", ".agents/loader.md", ".agents/directives/_directives.md", ".agents/directives/team.md"];
const rule = ".agents/directives/typescript.md";
const patterns = ["src/**/*.ts"];
const [command, ...options] = process.argv.slice(2);
const files = options.filter((_, index) => options[index - 1] === "--for");
// Like the real CLI: a page outside the context folder needs an exact ./ reference, and Git-ignored pages aren't sources.
const selected = options.slice(options.indexOf("frontmatter,body") + 1).filter((option, index, rest) => option !== "--for" && rest[index - 1] !== "--for");
const refused = command === "context" ? selected.filter((path) => (!path.startsWith("./") && !path.startsWith(".agents/")) || path.includes("/ignored/")) : [];
const matching = files.filter((file) => file.startsWith("src/") && file.endsWith(".ts"));

appendFileSync(process.env.STAND_IN_LOG, `${command}\n`);
if (existsSync(process.env.STAND_IN_BROKEN)) {
  // A CLI that can't start prints an error. One that can't read its settings answers in JSON that it failed.
  const failure = readFileSync(process.env.STAND_IN_BROKEN, "utf8");
  console[failure.startsWith("{") ? "log" : "error"](failure);
  process.exit(1);
}

if (refused.length > 0) {
  const findings = refused.map((path) => ({ severity: "error", code: "context.invalid-source", subject: { kind: "identifier", path: path.replace(/^\.\//u, ""), id: path } }));
  console.log(JSON.stringify({ command, status: "invalid-input", findings, data: { sources: [] } }));
  process.exit(4);
}

const source = (path) => ({
  path,
  parts: [{ part: "body", text: readFileSync(join(process.cwd(), path), "utf8") }],
  applicability: { matchingPaths: path === rule ? matching : [] },
  includedBecause: [],
});
const data = {
  context: () => ({
    sources: [...startup, ...selected.map((path) => path.replace(/^\.\//u, "")), ...(matching.length > 0 ? [rule] : [])].map(source),
    pendingConditions: matching.length > 0 ? [] : [{ source: rule, patterns }],
    onDemandMatches: [],
  }),
  find: () => ({ matches: [{ path: rule, applicability: { state: "pending", conditions: [{ source: rule, patterns }] } }] }),
  index: () => ({ changes: [], metadata: [], entrypoints: [] }),
};
console.log(JSON.stringify({ command, status: "completed", data: data[command]() }));
