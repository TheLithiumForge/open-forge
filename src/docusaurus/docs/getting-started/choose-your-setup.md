---
title: Choose your setup
description: Start from what you want your agent to do, pick the smallest setup that fits, and add the Extension that helps with it.
---

# Choose your setup

Pick what you want your agent to do, and this page gives you the smallest setup for it and the commands to get there.

A setup has two parts. The preset decides which folders you get, and [Extensions](../extensions/index.md) put ready-made files into those folders. E.g. the Planning Extension brings starters for Decisions and Tasks, and they go into the Templates folder. Minimal and Essentials leave that folder out, so you add it first.

## Pick a start

Find the row closest to your work. You can add more at any time:

| You want your agent to                                  | Preset     | Add the folder | Then install                                                                                                   |
| ------------------------------------------------------- | ---------- | -------------- | -------------------------------------------------------------------------------------------------------------- |
| Follow your rules and use the docs you already have     | Minimal    | None           | Nothing. Connect [your own docs](your-own-docs.md)                                                             |
| Record decisions, and pause and resume bigger work      | Essentials | Templates      | [Planning](../extensions/planning.md), [Observations and Handoffs](../extensions/observations-and-handoffs.md) |
| Review, debug and build the same careful way each time  | Essentials | Templates      | [Development](../extensions/development.md)                                                                    |
| Write product documents, and check results against them | Essentials | Templates      | [Project Documents](../extensions/project-documents.md), [Flows and Scenarios](../extensions/scenarios.md)     |
| Coordinate several related tasks                        | Essentials | Templates      | [Task Coordination](../extensions/orchestration.md)                                                            |
| Explore ideas and compare alternatives with you         | Full Core  | None           | [Collaboration](../extensions/collaboration.md)                                                                |
| Help with research, operations or a knowledge vault     | Essentials | Templates      | [Core Templates](../extensions/core-templates.md), then your own folders                                       |

If you aren't sure, start with Minimal. It has a place for your rules and for facts your team accepted, and your existing documents stay where they are.

## Set it up

This example sets up the second row, for recording decisions and resuming work:

1. Preview the preset, then install it:

   ```sh
   open-forge install --preset essentials --dry-run
   open-forge install --preset essentials
   ```

2. Add the Templates folder:

   ```sh
   open-forge route init templates --framework
   ```

3. Preview the two Extensions:

   ```sh
   open-forge extension install planning observations-and-handoffs --dry-run
   ```

   The plan says how many files it creates and where. If it says that starter files would be skipped, a folder is still missing. The plan names the folder and the command that adds it.

4. Install them, then commit the result:

   ```sh
   open-forge extension install planning observations-and-handoffs
   ```

5. Give your agent a normal task, and ask it to use what you added:

   > Record why we chose SQLite for this as a Decision.

## Change it later

Nothing here is final. Your own files stay when you change the setup:

- To add a folder, run `open-forge route init <folder> --framework`. If you installed an Extension before its folder, run `open-forge extension update <id>` afterwards to get its files.
- To look at all choices again, run `open-forge install --configure`.
- To remove an Extension, run `open-forge extension remove <id>`.

Take care when you switch from Essentials to Full Core. Essentials keeps new notes in Working Memory out of Git, and Full Core doesn't. The plan shows it as `memory/working: add with Git-ignored contents -> add`. Afterwards `git status` lists your private notes as new files, so move the ones you don't want to share first.

[Installation](installation.md#choose-the-installed-routes) lists what each preset contains, and [Extensions](../extensions/index.md) explains every package.

**Next:** [Connect your own docs](your-own-docs.md).
