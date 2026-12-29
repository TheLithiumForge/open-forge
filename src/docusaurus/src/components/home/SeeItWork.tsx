import type { ReactNode } from "react";
import Link from "@docusaurus/Link";
import Heading from "@theme/Heading";
import Terminal, { type TerminalLine } from "@site/src/components/terminal/Terminal";
import styles from "./home.module.css";

interface Scene {
  readonly title: string;
  readonly body: ReactNode;
  readonly link: string;
  readonly linkLabel: string;
  readonly terminalTitle: string;
  readonly lines: readonly TerminalLine[];
}

const scenes: readonly Scene[] = [
  {
    title: "Rules that follow your files",
    body: "Say which files a rule is for. Your agent reads it when the work reaches one of them, and skips it for everything else.",
    link: "/docs/getting-started/rules-for-files",
    linkLabel: "Write your first one",
    terminalTitle: "What an agent reads before it changes csv.ts",
    lines: [
      { text: "open-forge context --for src/export/csv.ts --content paths", kind: "command" },
      { text: "AGENTS.md", kind: "dim" },
      { text: ".agents/loader.md", kind: "dim" },
      { text: ".agents/directives/_directives.md", kind: "dim" },
      { text: ".agents/directives/exports.md", kind: "accent" },
      { text: ".agents/memory/_memory.md", kind: "dim" },
      { text: ".agents/memory/crystallized/_crystallized.md", kind: "dim" },
    ],
  },
  {
    title: "Your docs, where they are",
    body: (
      <>
        Your team keeps writing in <code>docs/</code>. Connect the folder once, and agents find every document in it by its description. Nothing moves.
      </>
    ),
    link: "/docs/getting-started/your-own-docs",
    linkLabel: "Connect your docs",
    terminalTitle: "Connect a docs folder",
    lines: [
      { text: "open-forge route include docs", kind: "command" },
      { text: "Included 'docs'." },
      { text: "Next: open-forge index", kind: "dim" },
      { text: "open-forge index", kind: "command" },
      { text: "Created 1 entrypoint and completed metadata in 3 files." },
      { text: "  docs/_docs.md  0 -> 3 entries", kind: "accent" },
    ],
  },
  {
    title: "Leave with everything you wrote",
    body: "Uninstall takes out what Open Forge installed. Your rules, notes and text stay. Look at the plan first, or export a clean copy to another folder.",
    link: "/docs/getting-started/keep-your-documents",
    linkLabel: "Export or uninstall",
    terminalTitle: "Look before you leave",
    lines: [
      { text: "open-forge uninstall --dry-run", kind: "command" },
      { text: "Would remove Open Forge with 10 changes." },
      { text: "  delete    5 unchanged files Open Forge installed", kind: "dim" },
      { text: "  rewrite   AGENTS.md  (only Open Forge's section goes, your text stays)", kind: "dim" },
      { text: "Your own files stay: 2 under .agents", kind: "accent" },
      { text: "No files were changed." },
    ],
  },
];

/** One idea per row, with real output beside it. */
export default function SeeItWork(): ReactNode {
  return (
    <section className={styles.section}>
      <div className={`container ${styles.scenes}`}>
        {scenes.map((scene) => (
          <article key={scene.title} className={styles.scene}>
            <div className={styles.sceneText}>
              <Heading as="h2" className={styles.sectionTitle}>
                {scene.title}
              </Heading>
              <p className={styles.sectionLead}>{scene.body}</p>
              <Link to={scene.link} className={styles.cardLink}>
                {scene.linkLabel} →
              </Link>
            </div>
            <Terminal title={scene.terminalTitle} lines={scene.lines} />
          </article>
        ))}
      </div>
    </section>
  );
}
