---
open-forge:
  description: Define Tool install checks and effects
  tags: [Memory, Document, CLI, Tool, CurrentTruth]
---

# Tool install behavior

Tool install behavior is the flow behind `tool install`.
For example, when CodeGraph is already installed, Install skips the npm command and still runs CodeGraph's project setup.

Status: Lean design decided on 17 November 2026.

## Named install

1. On Windows, stop when the tool has a project setup and the workspace root is a [network path](../behavior.md#commands). Say to map the folder to a drive letter. Then read the settings, detect the tool and read its integration files. Stop on a conflict. Stop when the folder has no Open Forge `.agents` folder, because the tools list has nowhere to go, and say to run `open-forge install` first.
2. Check the tool's package manager or runner unless the tool is already installed. Stop if it's missing.
3. Show the plan and obtain consent. When the tool is installed, has no project setup and every change is in place, report that there's nothing to do and stop.
4. Run the install command unless the tool is already installed.
5. Run the tool's project setup, if it has one. Running it again repairs the setup.
6. Plan Open Forge's changes again, because the setup may have changed the files. Apply the integration changes that are missing, then add the ID to the settings `tools` list if it's missing. Change only files that the accepted plan named, or fewer. Leave a change to another file out, name it and say to run the command again. `--yes` accepts every change this command makes.

## Bare install

1. Read the settings `tools` list and detect each configured tool. Stop when the list is in the file twice, because neither one is complete.
2. If none are configured, or all are installed, report that and run nothing.
3. Check every missing tool's package manager or runner. If any is missing, run nothing and list what to install.
4. Show the plan and obtain consent.
5. Run each missing tool's install command in catalogue order.

Bare Install never runs project setup or changes files. The project configuration already exists. So it also works when the workspace root is a network path.

## Results

Stop at the first failed command or change.
Report done, failed, interrupted and not-started steps separately.
End a finished run with the next step of each tool it installed or set up. The tools print such hints themselves, but of a finished command's output the report keeps only the warnings.
`--dry-run` runs only the version checks, changes no files and asks nothing.
Use the common status precedence and shared schema-3 exits.

## Conformance

Required cases cover:

- A plan and run for each tool, with the install step skipped when the tool is detected.
- A missing package manager or runner, which runs nothing.
- A failed command with its exit code, output tail and next step.
- No consent without a terminal, a declined plan and `--dry-run`.
- Bare install with nothing configured, nothing missing and one missing tool.
- A named install with nothing to run or change.
- A folder without Open Forge.
- A network path on Windows, for a tool with a project setup.
- Unchanged unrelated settings and file content.
- A setup that changes a file so that Open Forge would have to change more than the accepted plan named.
