import assert from "node:assert/strict";
import { AllTargets } from "./targets.ts";
import { deliveryCommands, type DeliveryCommand } from "./commands.ts";
import { parseArgs } from "node:util";
import { CiCommand } from "./ci/command-names.ts";
import { SmokeOption } from "./ci/smoke-checks.ts";
import { DeliveryOption } from "./option-names.ts";

const flags = {
  rid: { type: "string", description: "Native RID; defaults to this host and must match it." },
  targets: { type: "string", description: "Comma-separated wrapper/release RIDs; defaults to all six supported targets. Does not cross-compile." },
  sha: { type: "boolean", description: "Append the current commit SHA to the built version." },
  offline: { type: "boolean", description: "Restore using cached dependencies only; cannot combine with --no-restore." },
  "no-restore": { type: "boolean", description: "Reuse an earlier restore; cannot combine with --offline." },
  "skip-tests": { type: "boolean", description: "Skip .NET qualification and npm installation tests; mark packages untested." },
  plan: { type: "boolean", description: "Print stages and effective arguments without executing them." },
  tag: { type: "string", description: "npm distribution tag, such as preview or latest." },
  "dry-run": { type: "boolean", description: "Validate and print an offline publication plan; no registry contact." },
  [DeliveryOption.from]: { type: "string", description: "Collected release directory. See the command's defaults and version requirements." },
  target: { type: "string", description: "Publication destination: github, npm or all (default)." },
  wait: { type: "string", description: "Seconds to wait at the publication checkpoint, default 60." },
  [DeliveryOption.to]: { type: "string", description: "Previous version to restore on npm channels." },
  channels: { type: "string", description: "Comma-separated npm tags. Defaults to latest plus the bad version's prerelease channel." },
  apply: { type: "boolean", description: "Check every previous version, then apply the printed channel changes. Only the alias may lack it and be skipped." },
  preid: { type: "string", description: "Prerelease identifier passed to npm version, such as beta." },
  log: { type: "string", description: "Write complete stdout and stderr to this file while printing them." },
  run: { type: "string", description: "GitHub workflow run ID to watch." },
  limit: { type: "string", description: "Number of recent completed Build runs to compare, 1 to 50, default 10." },
  commit: { type: "string", description: "Full Git commit SHA to qualify inside WSL." },
  [DeliveryOption.version]: { type: "string", description: "Exact published version to check or recover from." },
  [SmokeOption.aliases]: { type: "boolean", description: "Also check the published npm alias and PyPI wheel. Use only after both exist." },
  pypi: { type: "boolean", description: "Include PyPI wheels in the publication checkpoint." },
  "npm-alias": { type: "boolean", description: "Include the unscoped npm alias. Off unless RELEASE_NPM_ALIAS=true." },
  help: { type: "boolean", short: "h", description: "Show this command's options." },
} as const;

export function readOptions(command: DeliveryCommand, args = process.argv.slice(2)) {
  const allowed: readonly (keyof typeof flags)[] = [...deliveryCommands[command].options, "help"];
  const commandFlags = command === CiCommand.watch ? { ...flags, sha: { type: "string" as const, description: "Commit SHA to watch." } } : flags;
  const { values } = parseArgs({ args, options: commandFlags });
  for (const name of Object.keys(values))
    assert.ok(
      allowed.some((key) => key === name),
      `${command} does not accept --${name}. Run npx forge ${command} --help.`,
    );
  assert.ok(!(values.offline && values["no-restore"]), "Choose --offline or --no-restore, not both.");
  if (values.help) {
    printCommandHelp(command, deliveryCommands[command]);
    return undefined;
  }
  // The watch command owns a string --sha. Build commands retain the existing boolean --sha.
  const { sha, ...other } = values;
  return { ...other, ...(typeof sha === "boolean" ? { sha } : {}), ...(typeof sha === "string" ? { commitSha: sha } : {}) };
}

export function printCommandHelp(
  name: string,
  command: { description: string; options: readonly (keyof typeof flags)[]; usage?: string; details: readonly string[]; examples: readonly string[] },
): void {
  const names: readonly (keyof typeof flags)[] = [...command.options, "log", "help"];
  process.stdout.write(`Usage: npx forge ${command.usage ?? `${name} [options]`}
${command.description}

${command.details.join("\n")}

Options:
${names
  .map((name) => {
    const flag = name === "sha" && command.options.includes("run") ? { type: "string", description: "Commit SHA to watch." } : flags[name];
    return `  ${name === "help" ? "-h, " : ""}--${name}${flag.type === "string" ? " <value>" : ""}  ${flag.description}`;
  })
  .join("\n")}
${command.options.includes("targets") || command.options.includes("rid") ? `\nSupported RIDs: ${AllTargets.join(", ")}.\n` : ""}
Examples (from the repository root):
${command.examples.map((example) => `  npx forge ${example}`).join("\n")}

Guide: scripts/delivery/README.md
`);
}
