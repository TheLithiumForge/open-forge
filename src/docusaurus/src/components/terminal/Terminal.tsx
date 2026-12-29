import type { ReactNode } from "react";
import styles from "./terminal.module.css";

/** One line of a terminal. Without a kind it's plain output. */
export interface TerminalLine {
  readonly text: string;
  readonly kind?: "command" | "strong" | "dim" | "accent";
}

interface TerminalProps {
  /** Says what the reader is looking at, for example who runs the command and where. */
  readonly title: string;
  readonly lines: readonly TerminalLine[];
}

const kindClass = {
  command: styles.command,
  strong: styles.strong,
  dim: styles.dim,
  accent: styles.accent,
} as const;

/** Real output in a dark window. Shorten it with care, and never invent a line. */
export default function Terminal({ title, lines }: TerminalProps): ReactNode {
  return (
    <figure className={styles.window}>
      <figcaption className={styles.title}>{title}</figcaption>
      <pre className={styles.screen}>
        <code>
          {lines.map((line, index) => (
            <span key={`${index}-${line.text}`} className={`${styles.line} ${line.kind === undefined ? "" : kindClass[line.kind]}`}>
              {line.text === "" ? " " : line.text}
              {"\n"}
            </span>
          ))}
        </code>
      </pre>
    </figure>
  );
}
