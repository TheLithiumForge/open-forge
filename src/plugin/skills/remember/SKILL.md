---
name: remember
description: Save a durable outcome from the current work into the right Open Forge Memory record. Use when the user asks to remember, record, or keep something for later work, or at closeout when an accepted result or unsettled finding would otherwise be lost.
---

# Save An Outcome To Open Forge Memory

The workspace's own Memory rules decide what to save and where. This Skill only gives the steps. Where they differ, follow the workspace.

1. Load the Memory rules with `open-forge context memory` and read them.
2. Decide whether the outcome is worth saving. Future work needs it when it holds an accepted result, its reasoning, a required behavior, or a finding worth revisiting. "Nothing worth saving" is a valid answer. Say so and stop.
3. Pick the state that matches the outcome:
   - Crystallized: accepted knowledge that should stay current
   - Emerging: useful material that isn't accepted yet
   - Working: temporary context needed to resume unfinished work
4. Look for an existing record first with `open-forge route list memory` and `open-forge find --tag <tag>`. Update a suitable record instead of creating a second one.
5. Otherwise, create a Markdown file in the narrowest suitable route. Give it `description` and `tags` frontmatter in the form `.agents/open-forge.json` declares. State the source and any uncertainty that affects trust.
6. When an accepted outcome explains code you're already changing, link to its heading from the narrowest place that needs the explanation, such as `// @open-forge <path>#<heading> <why>`. Skip it when a nearby comment already leads there.
7. Preview generated navigation with `open-forge index --dry-run`, then run `open-forge index`.
8. Tell the user which file you saved and why it belongs there. Accepted rules for future agent behavior belong in a Directive, not Memory, so suggest that instead when it fits.
