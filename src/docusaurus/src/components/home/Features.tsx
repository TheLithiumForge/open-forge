import type { ReactNode } from "react";
import Link from "@docusaurus/Link";
import Heading from "@theme/Heading";
import styles from "./home.module.css";

interface Feature {
  readonly title: string;
  readonly body: ReactNode;
  readonly link: string;
  readonly linkLabel: string;
}

const features: readonly Feature[] = [
  {
    title: "Works in your agent tool",
    body: (
      <>
        Every tool that reads <code>AGENTS.md</code> or <code>CLAUDE.md</code> can follow it. In Claude Code, Codex and GitHub Copilot, an optional plugin brings the right files on
        its own.
      </>
    ),
    link: "/docs/plugin",
    linkLabel: "Set up the plugin",
  },
  {
    title: "Memory you can trust",
    body: "Temporary notes, unconfirmed findings, accepted knowledge and history each have their own place, so an agent knows what it can rely on.",
    link: "/docs/concepts/memory",
    linkLabel: "How Memory works",
  },
  {
    title: "Code linked to its reasons",
    body: "A comment can name the document that explains the code. The CLI tells you when a link breaks and repairs it after a move.",
    link: "/docs/getting-started/link-code-and-docs",
    linkLabel: "Link code and docs",
  },
  {
    title: "A preview for every change",
    body: (
      <>
        Every command that changes files shows its plan with <code>--dry-run</code>. The CLI is optional, because it's all plain Markdown that you can edit yourself.
      </>
    ),
    link: "/docs/cli",
    linkLabel: "Working with the CLI",
  },
  {
    title: "Code search if you want it",
    body: "Install a supported code search tool with one command. You see what its installer changes before you agree.",
    link: "/docs/cli/tools",
    linkLabel: "Add code search",
  },
  {
    title: "Optional Extensions",
    body: "Ready-made files for planning, project documents, reviews and debugging. Install the ones that fit, and leave out the rest.",
    link: "/docs/extensions",
    linkLabel: "Browse Extensions",
  },
];

export default function Features(): ReactNode {
  return (
    <section className={styles.section}>
      <div className="container">
        <Heading as="h2" className={styles.sectionTitle}>
          More to use
        </Heading>
        <div className={styles.featureGrid}>
          {features.map((feature) => (
            <article key={feature.title} className={styles.card}>
              <Heading as="h3" className={styles.cardTitle}>
                {feature.title}
              </Heading>
              <p>{feature.body}</p>
              <Link to={feature.link} className={styles.cardLink}>
                {feature.linkLabel} →
              </Link>
            </article>
          ))}
        </div>
        <p className={styles.featureLinks}>
          <Link to="/docs/highlights">Find what fits your work →</Link>
        </p>
      </div>
    </section>
  );
}
