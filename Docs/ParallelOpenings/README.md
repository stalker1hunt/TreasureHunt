# Change request · Open two chests at once

[Back to the four projects](../../README.md) · [Source and player measurements](../Comparison/README.md)

The four projects ship with exactly **one** active opening. The same change was implemented on a separate copy of each one. Optional patches are included for V1, V3 and V4. For V2, only the results are listed. The V1 change covers gameplay and UI code only. The other three also include test changes. The demonstration leaves the initial rules of each baseline intact.

## The player contract

- A designer sets **Max Parallel Openings** in GameSettings. The default is 1. An active round allows up to the smaller of this number and the attempts left.
- Tap A then B. Both progress bars advance independently. Tap A again and its timer keeps running. With both slots full, tapping C cancels the oldest, A. B keeps its progress.
- Invalid taps and cancellations cost nothing. A miss removes its own timer and spends one attempt.
- Resolve completions in main-thread callback order. A win credits exactly one prize and cancels the remaining timers. After a loss or restart, an old timer cannot affect the next round.
- Pause clears all active timers for free. With one attempt remaining, a new choice always replaces the old one.

## Compare the changes

| Version | Runtime C# files | Lines added / removed | Test files | EditMode + PlayMode |
| --- | ---: | ---: | ---: | ---: |
| [V1 · Monolith](V1-Monolith.patch) | 3 | +27 / −20 | 0 | — |
| V2 · Lightweight | 5 | +36 / −22 | 1 | 8 + 0 |
| [V3 · Original](V3-Original.patch) | 7 | +49 / −23 | 2 | 12 + 4 |
| [V4 · Overengineered](V4-Overengineered.patch) | 20 | +109 / −48 | 2 | 14 + 6 |

The counts describe the suites available after each change. V2 checks the two-timer rules in EditMode with a timer supplied by the test. To see both progress bars in V1, follow the steps below in Play. The line counts come from the added and removed runtime C# lines of each change, including formatting. V4 also writes one serialized default. The test changes are excluded from the runtime line counts. The implementations were developed in parallel, so a wall-clock comparison would be misleading.

**V1.** The [controller](../../Variants/V1-Monolith/Assets/TreasureHunt/Scripts/MonoTreasureHuntController.cs) can keep an ordered list of coroutine handles. It already owns selection, cancellation and the attempt count. This localized the edit. Exercising it takes a running scene.

**V2.** [TreasureHuntGame](../../Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntGame.cs) owns the list of cancellation sources. The presenter and chest view need to keep the second progress bar alive. The round and payout logic remain unchanged.

**V3.** [ChestOpeningOperation](../../Variants/V3-Original/Assets/TreasureHunt/Scripts/Opening/ChestOpeningOperation.cs) already owns one timer. Its implementation is unchanged. Single-opening assumptions still appear in the service interface, session and presenter. The patch changes those call sites and uses operation identity when an old wait completes.

**V4.** The limit crosses the configuration document, the aggregate, a selection rule and the scheduling code. The [state machine](../../Variants/V4-Overengineered/Assets/TreasureHunt/Scripts/Domain/StateMachine/RoundStateMachine.cs) needs to distinguish a completed timer with another still running. The query, snapshot, reactive view model and binding also need to represent several simultaneous progress values.

## Try it locally

Use a clean working copy. Close the Unity project first. Run the following commands from the repository root. Replace the filename to try another version.

```sh
git apply --check Docs/ParallelOpenings/V3-Original.patch
git apply Docs/ParallelOpenings/V3-Original.patch
```

Open the corresponding project, set **Max Parallel Openings** to **2** in **Assets → TreasureHunt → Configs → GameSettings**, and enter Play. Use at least three chests, two attempts and a long enough timer to see both bars. Try A → B → C, then pause. To check the old behavior, set the limit back to 1. V3 and V4 have both EditMode and PlayMode suites.

Before reversing the patch, exit Play, restore the Inspector value and undo any unrelated local edits you made to the affected files. A temporary working copy is useful here.

```sh
git apply --reverse --check Docs/ParallelOpenings/V3-Original.patch
git apply --reverse Docs/ParallelOpenings/V3-Original.patch
```

This is one change request. The smallest diff for parallel timers does not predict the cost of persistence, new reward behavior or a remote authority.
