---
open-forge:
  description: "Reviewed scenario collections with explicit selection and target changes"
  tags: [Memory, Document, CLI, Scenario]
---

# Scenarios

## Reading The Cases

These are reviewed user outcomes. Each stable ID identifies one reviewed source case. The shared actor and goal apply unless a case narrows them:

- The shared actor is a maintainer completing the user task through the public CLI, without knowing its implementation or internal state model and without invoking internal CLI methods.
- A command collection states its shared goal at the top. In the [cross-command collection](experience.md), the Situation of a case is also its goal.

Describe expected behavior before executing it, and keep real state checks separate from text snapshots. Multiple named snapshots can capture different steps or views of one test. Use direct assertions for meaning and effects, not arbitrary strings. Record the actual outcome, state and communication separately from the case.

The [Experience scope](../_experience.md#scope-and-acceptance) says which targets are current behavior and what must be validated before new tests. Current command contracts define the exact existing interface, output and operation behavior. Where a case differs, reconcile the difference before implementation.

### Dispositions

The Disposition says why a case is here:

- **Added** retains a useful user outcome. Unless the case gives another reason, it was worth retaining as an independently checked user outcome: the one its Expected result states.
- **Improved and added** revises the supplied case. Its Expected result states the revised target explicitly as a **Reviewed target**.
- **Accepted, Task 79** marks [current Task 79 behavior](#task-79-coverage).
- **Deferred** and **Not added** cases remain short traceability stubs, not selected or adopted specifications. A deferred case retains only its identity and reason. The table below defines the reasons that several cases share.

Selection does not mean execution passed, and no disposition claims that the current executable passes. The source pack's proposed output catalogue and contract rewrite were not adopted. The [assessment](../assessment.md) lists the disposition of every supplied case.

| Shared deferral reason | Why the case is deferred                                                                                                                                                 | Required before reconsideration                                                                                                           |
| ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------- |
| No failure mechanism   | No concrete unexpected failure mechanism or reproducible fixture is supplied. A generic outcome row adds no executable user scenario yet.                                | Supply a plausible public/OS failure mechanism and independently verified fixture. Do not inject arbitrary private result states.         |
| No signal boundary     | It repeats the cancellation outcome without a concrete signal boundary. Retain [X09](experience.md#x09) as the shared invariant until a distinct fixture earns coverage. | Use a real signal-capable process, a deterministic observed boundary and a `TERMINAL`. A timeout or invalid argument is not cancellation. |
| No recovery fault      | Retained recovery matters, but this generic permutation has no demonstrated recovery-requiring plan or reliable post-success cleanup fault.                              | Prove this exact plan requires recovery and synchronize successful effects with denied cleanup of its positively identified bundle.       |

### Fixtures And Execution Constraints

A Fixture line names a recipe from [Experience Fixtures](../fixtures.md), not an instantiated workspace. An Execution constraint names the [proof](../fixtures.md#capability-dependent-cases) that the run must provide, such as `READ-DENIED`. A missing fixture produces not-run or fixture-unavailable, never a product pass.

### Verifying A Reviewed Target

Verify every case that states a **Reviewed target** this way. Observe whether the reviewed target is achieved. Compare affected paths, relevant ownership and source bytes independently of the report. Preserve content outside the requested change. Record current disagreement as a failure or unresolved contract difference, not a new expectation.

In a cross-command case with a **Reviewed target**, the person also sees an explanation of the independently observed result, useful warning or genuinely necessary stop. Avoid requiring the user to repair unrelated content. Exact copy remains to be reviewed against the current interface.

## Task 79 coverage

Task 79 changes X02 to X05 and X16 and adds X32 to X50 for completion, identity evidence, safety and batch continuation. Command cases C05-13 to C05-22, C02-13 to C02-20 and C06-14 to C06-24 support changed F03, F05 and F08 and new F29 to F31. All these cases specify current command behavior, accepted under D1 to D4. The [Task 79 flows](../flows/_flows.md#task-79-flows) name the decisions, design and contracts behind them.

Compare actual bodies, supplied metadata, comments, unknown keys, directory inventory and generated rows independently of output. Record streams and exit, then run the printed continuation on the same state.

The command cases use their linked scenario and its exact branch state. No fresh workspace is substituted between journey steps:

1. Run the collection's command with the selected workspace.
2. For mutating commands preview first, then apply and run the printed continuation.

The result follows the linked scenario and the command Interface's exact Task 79 text, finding codes and additive values. A complete result never hides an unproven target or skipped file.

## Task 86 Runtime Expectations

- For the cross-command cases and for Index, Repair, Library Attach, Library Sync and Library Detach, check locking and new recovery bundles against [Runtime State Of Writing Commands](../../shared-operation-contract.md#runtime-state-of-writing-commands).
- For Route Init, Create, Update, Move and Remove and for Extension Install, Update and Remove, check warnings about earlier recovery data against [Recovery History In Writing Commands](../../shared-operation-contract.md#recovery-history-in-writing-commands).
- For Cleanup, use the [expectations in its collection](commands/c07-cleanup.md#task-86-runtime-expectations).

## Entries

- [Reviewed command-local scenario collections](commands/_commands.md) - #Memory #Document #CLI #Scenario
- [Cross-command experience scenarios](experience.md) - #Memory #Document #CLI #Scenario #Evergreen
