---
name: context
description: Load the Open Forge rules and knowledge that apply to specific files, including rules limited by applyTo patterns. Use before working on named files in an Open Forge workspace, or when the user asks which rules apply to a file.
---

# Load Open Forge Context For Files

Some Open Forge rules apply only to matching files through `applyTo` patterns. They load only when the CLI knows which files the work touches.

When this plugin's hooks run, rules for a file you read or edit arrive by themselves with the tool's result. Use these steps for files you plan to create before you touch them, for a scope the task selects, or when a session gets no Open Forge notices at all.

1. Collect every file the task will investigate, create, change, delete, rename, or review, including planned files. Files read only for background don't count.
2. Run `open-forge context --for <file> --for <file>`, one `--for` per file. This returns the startup context with those files' conditions applied.
3. When the task also needs a selected scope, add its source ID and omit what's already loaded: `open-forge context <source-id> --additions-only --for <file>`. Find source IDs with `open-forge route list`.
4. When a notice points at an on-demand source, load it with `open-forge context <source-id> --additions-only --for <file>` so its required rules arrive at once.
5. Read what the command returns and follow it. Follow the required-read links it contains too, since the CLI follows loading tags, not prose instructions.
6. When the work reaches a new file, run the command again for that file.

If the CLI is missing, follow `AGENTS.md` and the loader by hand instead.
