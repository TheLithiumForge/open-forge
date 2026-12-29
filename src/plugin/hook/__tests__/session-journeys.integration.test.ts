import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { chmodSync, copyFileSync, cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { delimiter, dirname, join } from "node:path";
import { test } from "node:test";
import { findWorkspace } from "../../context/workspace-layout.ts";
import { Harness, PluginEvent } from "../../harness.ts";
import { isRecord, stringField } from "../../json/json-value.ts";
import { sameStartupNotice, unavailableNotice } from "../../notices/notice-text.ts";
import { windowsPlatform } from "../../workspace-path.ts";

/** Whole sessions through the real hook entry, with a stand-in CLI on PATH. */

const pluginRoot = join(import.meta.dirname, "..", "..");
const typescriptRule = "Name every timeout.";
const teamRule = "Ask before you deploy.";
const project = {
  "AGENTS.md": "Read .agents/loader.md first.\n",
  "CLAUDE.md": "@AGENTS.md\n@.agents/loader.md\n",
  ".agents/loader.md": "# Loader\n",
  ".agents/directives/_directives.md": "# Directives\n",
  ".agents/directives/team.md": `${teamRule}\n`,
  ".agents/directives/typescript.md": `${typescriptRule}\n`,
  "src/a.ts": "",
  "src/b.ts": "",
  "src/c.ts": "",
} as const;

type Step = Readonly<Record<string, unknown>> & { readonly cwd: string };

class Session {
  readonly folder = mkdtempSync(join(tmpdir(), "open-forge-session-"));
  readonly #bin = join(this.folder, "bin");
  readonly #log = join(this.folder, "starts.log");
  readonly #broken = join(this.folder, "broken");
  hookEntry = join(pluginRoot, "hook", "hook.ts");

  constructor() {
    mkdirSync(this.#bin);
    copyFileSync(join(pluginRoot, "__tests__", "stand-in-cli.mjs"), join(this.#bin, "stand-in-cli.mjs"));
    writeFileSync(join(this.#bin, "open-forge.cmd"), '@node "%~dp0stand-in-cli.mjs" %*\r\n');
    writeFileSync(join(this.#bin, "open-forge"), '#!/bin/sh\nexec node "$(dirname "$0")/stand-in-cli.mjs" "$@"\n');
    chmodSync(join(this.#bin, "open-forge"), 0o755);
    writeFileSync(this.#log, "");
  }

  /** A workspace below the session's folder, with some files changed. */
  workspace(name: string, changes: Readonly<Record<string, string>> = {}): string {
    const root = join(this.folder, name);
    for (const [path, text] of Object.entries({ ...project, ...changes })) {
      mkdirSync(join(root, dirname(path)), { recursive: true });
      writeFileSync(join(root, path), text);
    }
    return root;
  }

  breakCli(message = "The CLI is broken."): void {
    writeFileSync(this.#broken, message);
  }

  repairCli(): void {
    rmSync(this.#broken);
  }

  /** How often the hook started the CLI so far. */
  cliStarts(): number {
    return readFileSync(this.#log, "utf8").split("\n").length - 1;
  }

  /** Run one hook and return the context it adds. */
  hook(event: PluginEvent, input: Step, harness: Harness = Harness.claude): string {
    const system = [process.env["SystemRoot"] ?? "", "System32"].join("\\");
    const run = spawnSync(process.execPath, [this.hookEntry, harness, event], {
      encoding: "utf8",
      input: JSON.stringify({ session_id: "session-1", ...input }),
      env: {
        ...process.env,
        PATH: [this.#bin, dirname(process.execPath), ...(process.platform === windowsPlatform ? [system] : ["/usr/bin", "/bin"])].join(delimiter),
        CLAUDE_PLUGIN_DATA: join(this.folder, "data"),
        PLUGIN_DATA: "",
        STAND_IN_LOG: this.#log,
        STAND_IN_BROKEN: this.#broken,
      },
    });
    assert.equal(run.status, 0, run.stderr);
    const output: unknown = run.stdout === "" ? {} : JSON.parse(run.stdout);
    return isRecord(output) && isRecord(output["hookSpecificOutput"]) ? (stringField(output["hookSpecificOutput"], "additionalContext") ?? "") : "";
  }

  start(cwd: string): string {
    return this.hook(PluginEvent.sessionStart, { cwd, source: "startup" });
  }

  /** One step in which the agent reads these files at the same time and sees all of each. */
  read(cwd: string, ...files: readonly string[]): string {
    const response = (file: string): string => (existsSync(file) ? readFileSync(file, "utf8") : "File does not exist.");
    return this.hook(PluginEvent.afterTool, { cwd, tool_calls: files.map((file) => ({ tool_name: "Read", tool_input: { file_path: file }, tool_response: response(file) })) });
  }
}

function journey(name: string, run: (session: Session) => void, skip = false): void {
  test(name, { skip }, () => {
    const session = new Session();
    try {
      run(session);
    } finally {
      rmSync(session.folder, { recursive: true, force: true });
    }
  });
}

const count = (text: string, part: string): number => text.split(part).length - 1;
/** Some journeys need a folder outside every workspace, which the temporary folder usually is. */
const isTemporaryFolderOutside = findWorkspace(tmpdir()) === undefined;

journey("files read together bring their rule once, and later files don't bring it again", (session) => {
  const shop = session.workspace("shop");
  assert.equal(count(session.start(shop), teamRule), 1);
  const together = session.read(shop, join(shop, "src/a.ts"), join(shop, "src/b.ts"));
  assert.equal(count(together, typescriptRule), 1);
  assert.match(together, /typescript\.md applies to src\/a\.ts, src\/b\.ts/u);
  assert.equal(session.read(shop, join(shop, "src/c.ts")), "");
});

journey("a README that the agent read first doesn't cost it the rules for a file, not even one that Git ignores", (session) => {
  const shop = session.workspace("shop", {
    ".agents/open-forge.json": JSON.stringify({ outsideRoutes: ["docs"] }),
    "docs/README.md": "# Handbook\n",
    "docs/ignored/README.md": "# Drafts\n",
  });
  session.start(shop);
  session.read(shop, join(shop, "docs/README.md"), join(shop, "docs/ignored/README.md"));
  const rules = session.read(shop, join(shop, "src/a.ts"));
  assert.equal(count(rules, typescriptRule), 1);
  assert.equal(count(rules, "# Handbook"), 0);
  assert.equal(session.read(shop, join(shop, "src/b.ts")), "");
});

journey("a second worktree with the same rules costs one line, and one with a changed rule brings only that", (session) => {
  const shop = session.workspace("shop");
  const feature = session.workspace("feature");
  const changed = session.workspace("changed", { ".agents/directives/team.md": "Deploy on Mondays.\n" });
  session.start(shop);
  session.read(shop, join(shop, "src/a.ts"));
  const same = session.read(feature, join(feature, "src/a.ts"));
  assert.ok(same.startsWith(sameStartupNotice(feature)), same);
  assert.match(same, /typescript\.md applies to src\/a\.ts/u);
  assert.equal(count(same, typescriptRule), 0);
  const different = session.read(changed, join(changed, "README.md"));
  assert.equal(count(different, "Deploy on Mondays."), 1);
  assert.equal(count(different, "# Directives"), 0);
});

journey("a file touched in another workspace brings its rules, without that workspace's startup text", (session) => {
  const shop = session.workspace("shop");
  const api = session.workspace("api", { ".agents/directives/typescript.md": "Return early.\n", ".agents/directives/team.md": "Version every route.\n" });
  session.start(shop);
  const visit = session.read(shop, join(shop, "src/a.ts"), join(api, "src/a.ts"));
  assert.equal(count(visit, typescriptRule), 1);
  assert.equal(count(visit, "Return early."), 1);
  assert.equal(count(visit, "Version every route."), 0);
  assert.ok(visit.includes(api) && visit.includes("- .agents/directives/team.md"), visit);
});

journey(
  "a session that starts beside the project gets the loader too, after the rules, because the harness didn't load it",
  (session) => {
    const shop = session.workspace("shop");
    const beside = join(session.folder, "beside");
    assert.equal(session.start(beside), "");
    const arrival = session.read(beside, join(shop, "src/a.ts"));
    assert.ok(arrival.includes(teamRule) && arrival.indexOf(teamRule) < arrival.indexOf("# Loader"), arrival);
  },
  !isTemporaryFolderOutside,
);

journey(
  "a session that starts above the project doesn't get the loader twice, because Claude Code loads it when it opens a file there",
  (session) => {
    const shop = session.workspace("shop");
    session.start(session.folder);
    const arrival = session.read(session.folder, join(shop, "src/a.ts"));
    assert.equal(count(arrival, teamRule), 1);
    assert.equal(count(arrival, "# Loader"), 0);
  },
  !isTemporaryFolderOutside,
);

journey("an Explore agent gets the rules even when AGENTS.md and the loader fill a message", (session) => {
  const shop = session.workspace("shop", { ".agents/loader.md": `# Loader\n${"x".repeat(9_000)}` });
  session.start(shop);
  const explore = session.hook(PluginEvent.subagent, { cwd: shop, agent_id: "agent-1", agent_type: "Explore" });
  assert.equal(count(explore, teamRule), 1);
  assert.ok(explore.includes("- .agents/loader.md"), explore.slice(-300));
  assert.equal(count(session.hook(PluginEvent.subagent, { cwd: shop, agent_id: "agent-2", agent_type: "general-purpose" }), "loader.md"), 0);
});

journey("a broken CLI is reported once, left alone while the agent works, and tried again with the next prompt", (session) => {
  const shop = session.workspace("shop");
  session.breakCli();
  assert.equal(session.start(shop), unavailableNotice);
  const starts = session.cliStarts();
  for (const file of ["src/a.ts", "src/b.ts", "src/c.ts"]) {
    assert.equal(session.read(shop, join(shop, file)), "");
  }
  assert.equal(session.cliStarts(), starts);
  session.repairCli();
  session.hook(PluginEvent.prompt, { cwd: shop });
  assert.equal(count(session.read(shop, join(shop, "src/a.ts")), teamRule), 1);
});

journey("after compaction the current worktree gets its context back, and the other one counts as unread", (session) => {
  const shop = session.workspace("shop");
  const feature = session.workspace("feature", { ".agents/directives/team.md": "Deploy on Mondays.\n" });
  session.start(shop);
  session.read(feature, join(feature, "src/a.ts"));
  assert.equal(count(session.hook(PluginEvent.sessionStart, { cwd: shop, source: "compact" }), teamRule), 1);
  assert.equal(count(session.read(feature, join(feature, "README.md")), "Deploy on Mondays."), 1);
});

journey("a CLI that says it failed counts as broken too", (session) => {
  const shop = session.workspace("shop");
  session.breakCli(JSON.stringify({ command: "context", status: "failed", data: null }));
  session.start(shop);
  const starts = session.cliStarts();
  session.read(shop, join(shop, "src/a.ts"));
  assert.equal(session.cliStarts(), starts);
});

journey("a long rule goes out whole or as a path, never cut, and only a delivered one counts as read", (session) => {
  const longRule = (name: string, size: number): Readonly<Record<string, string>> => ({
    ".agents/directives/typescript.md": `Rule of ${name}\n${"x".repeat(size)}\nEnd of ${name}\n`,
  });
  const shop = session.workspace("shop", longRule("shop", 8_000));
  const api = session.workspace("api", longRule("api", 2_700));
  const copy = session.workspace("copy", longRule("api", 2_700));
  session.start(shop);
  const both = session.read(shop, join(shop, "src/a.ts"), join(api, "src/a.ts"));
  assert.ok(Buffer.byteLength(both) <= 10_000 && both.includes("End of shop"), String(both.length));
  assert.equal(both.includes("Rule of api"), both.includes("End of api"));
  assert.ok(both.includes("- .agents/directives/typescript.md"), both.slice(-600));
  assert.equal(count(session.read(shop, join(copy, "src/a.ts")), "End of api"), 1);
});

journey("a rule that changed after the agent read it is sent again in the next worktree", (session) => {
  const changed = { ".agents/directives/typescript.md": "Name every timeout and its unit.\n" };
  const shop = session.workspace("shop");
  session.start(shop);
  session.read(shop, join(shop, "src/a.ts"));
  session.workspace("shop", changed);
  assert.match(session.hook(PluginEvent.prompt, { cwd: shop }), /changed on disk[^]*typescript\.md/u);
  assert.equal(session.hook(PluginEvent.prompt, { cwd: shop }), "");
  const feature = session.workspace("feature", changed);
  assert.equal(count(session.read(feature, join(feature, "src/a.ts")), "Name every timeout and its unit."), 1);
});

journey("a project installed inside another one brings its own rules, and the outer rules still count", (session) => {
  const shop = session.workspace("shop", { ".agents/directives/typescript.md": "Outer rule.\n" });
  const inner = session.workspace("shop/src/inner", { ".agents/directives/typescript.md": "Inner rule.\n", ".agents/open-forge.json": "{}" });
  session.workspace("shop/src/template", { ".agents/directives/typescript.md": "Template rule.\n" });
  session.start(shop);
  const nested = session.read(shop, join(inner, "src/a.ts"));
  assert.deepEqual([count(nested, "Outer rule."), count(nested, "Inner rule.")], [1, 1]);
  assert.equal(count(session.read(shop, join(shop, "src/template/src/a.ts")), "Template rule."), 0);
});

journey("a Codex patch to a file of another workspace brings that workspace's rule", (session) => {
  const shop = session.workspace("shop");
  const api = session.workspace("api", { ".agents/directives/typescript.md": "Return early.\n" });
  session.hook(PluginEvent.sessionStart, { cwd: shop, source: "startup" }, Harness.codex);
  const command = `*** Begin Patch\n*** Update File: ${join(api, "src/a.ts")}\n*** End Patch`;
  const patch = session.hook(PluginEvent.beforeTool, { cwd: shop, tool_name: "apply_patch", tool_input: { command } }, Harness.codex);
  assert.equal(count(patch, "Return early."), 1);
});

for (const source of ["compact", "clear"]) {
  journey(`when the CLI fails during a ${source}, everything the conversation lost comes back once it works`, (session) => {
    const shop = session.workspace("shop");
    session.start(shop);
    session.read(shop, join(shop, "src/a.ts"));
    session.breakCli();
    assert.ok(session.hook(PluginEvent.sessionStart, { cwd: shop, source }).startsWith(unavailableNotice));
    session.repairCli();
    session.hook(PluginEvent.prompt, { cwd: shop });
    const next = session.read(shop, join(shop, "src/b.ts"));
    assert.deepEqual([count(next, teamRule), count(next, typescriptRule)], [1, 1]);
  });
}

journey("starting to work in a workspace that was only visited brings the rest of its startup set", (session) => {
  const shop = session.workspace("shop");
  const api = session.workspace("api", { ".agents/directives/team.md": "Version every route.\n" });
  session.start(shop);
  assert.equal(count(session.read(shop, join(api, "src/a.ts")), "Version every route."), 0);
  assert.equal(count(session.read(api, join(api, "src/b.ts")), "Version every route."), 1);
  assert.equal(session.read(api, join(api, "src/c.ts")), "");
});

journey("a change in another workspace is reported when the work returns to it", (session) => {
  const shop = session.workspace("shop");
  const api = session.workspace("api", { ".agents/directives/team.md": "Version every route.\n" });
  session.start(shop);
  session.read(api, join(api, "src/a.ts"));
  session.read(shop, join(shop, "src/a.ts"));
  session.workspace("api", { ".agents/directives/team.md": "Version every route and event.\n" });
  assert.equal(session.hook(PluginEvent.prompt, { cwd: shop }), "");
  assert.match(session.read(api, join(api, "src/b.ts")), /changed on disk[^]*team\.md/u);
});

journey("the plugin runs below a package.json that makes other scripts CommonJS", (session) => {
  const shop = session.workspace("shop");
  const installed = join(session.folder, "home", "plugins", "open-forge");
  mkdirSync(installed, { recursive: true });
  writeFileSync(join(session.folder, "home", "package.json"), JSON.stringify({ type: "commonjs" }));
  cpSync(pluginRoot, installed, { recursive: true, filter: (path) => !path.includes("__tests__") });
  assert.ok(existsSync(join(installed, "package.json")));
  session.hookEntry = join(installed, "hook", "hook.ts");
  assert.equal(count(session.start(shop), teamRule), 1);
});
