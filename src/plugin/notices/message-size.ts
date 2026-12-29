/**
 * The size of a text as harness limits count it. Copilot limits bytes, Claude
 * Code characters and Codex tokens. UTF-8 bytes stay within all three, also for
 * text in scripts such as Chinese, where one character takes several bytes.
 */
export function messageSize(text: string): number {
  return Buffer.byteLength(text, "utf8");
}
