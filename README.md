# Treasure Hunt · Four Architectures, One Game

**How much code should it take to switch chests?** Four independent Unity projects implement the same game. Each gives the player nine chests, three attempts and two seconds to open a chest. Switch before the timer ends and the old chest closes for free. Only a completed miss spends an attempt.

| [V1 · Monolith](Variants/V1-Monolith/README.md) | [V2 · Lightweight](Variants/V2-Lightweight/README.md) | [V3 · Original](Variants/V3-Original/README.md) | [V4 · Overengineered](Variants/V4-Overengineered/README.md) |
| :---: | :---: | :---: | :---: |
| ![Start screen with both balances](Docs/Screenshots/V1.png) | ![Opening after a switch with all three attempts left](Docs/Screenshots/V2.png) | ![Gems flying to the balance](Docs/Screenshots/V3.png) | ![Winning chest with updated balance](Docs/Screenshots/V4.png) |

## Which one would I pick?

**For this game, V2.** Its rules and cancellation are tested without loading a scene. It needs no third-party packages. A tap passes through a presenter, a game and a round, so a new reader can follow it in a few minutes. I submitted V3 first. It is ready for a remote config and replaceable services, which a live game needs and this one doesn't yet.

The answer changes with the team, how long the code will live and what is likely to change next.

| Version | Fits when | Starts to hurt when |
| --- | --- | --- |
| V1 · Monolith | One developer builds a prototype and may throw it away. | A second feature needs the same controller, or a rule needs a test without a scene. |
| V2 · Lightweight | A small team ships a small feature and keeps changing it. | Settings arrive from a server, or several features share the same services. |
| V3 · Original | A live game loads its config remotely and replaces services in scene tests. | Nobody uses the extension points. Each one is still code to read. |
| V4 · Overengineered | Separate teams own separate layers, and the compiler has to enforce the boundaries. | The game is this small. Opening two chests touched 20 files. |

## Choose a project

Each row links to a short guide, a runnable project and the first file to read. **[V3 is the original submission](Variants/V3-Original/README.md)**, preserved from [a24a6d3](https://github.com/stalker1hunt/TreasureHunt/tree/a24a6d30e53a9f02194a900c9619a7b6494d6c4b).

| Project and guide | What to look for | Start reading here |
| --- | --- | --- |
| [V1 · Monolith](Variants/V1-Monolith/README.md) | One controller handles validation, the coroutine and the wallet. It reads the round from opened slots and attempts. uGUI with TextMeshPro. | [MonoTreasureHuntController](Variants/V1-Monolith/Assets/TreasureHunt/Scripts/MonoTreasureHuntController.cs) |
| [V2 · Lightweight](Variants/V2-Lightweight/README.md) | A presenter wires the same uGUI board to a C# round. [RoundState](Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/Gameplay/RoundState.cs) tracks Playing, Won and Lost. Task and Awaitable handle timing. | [GamePresenter](Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/GamePresenter.cs) → [TreasureHuntGame](Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntGame.cs) |
| [V3 · Original](Variants/V3-Original/README.md) | A session coordinates services. Each operation owns a timer. The config loads before UI Toolkit binds the board. | [Session](Variants/V3-Original/Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntSession.cs) → [Opening service](Variants/V3-Original/Assets/TreasureHunt/Scripts/Opening/ChestOpeningService.cs) |
| [V4 · Overengineered](Variants/V4-Overengineered/README.md) | Trace a tap through a mediator, a hierarchical state machine, a reward pipeline and reactive UI Toolkit bindings. | [GameMediator](Variants/V4-Overengineered/Assets/TreasureHunt/Scripts/Application/GameMediator.cs) → [SelectChestHandler](Variants/V4-Overengineered/Assets/TreasureHunt/Scripts/Application/Handlers/SelectChestHandler.cs) |

**Compare V1 and V2 first.** Follow a winning tap. V1 checks whether the winning slot is open. In V2, [GameRound.TryReveal](Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/Gameplay/GameRound.cs) sets the state to Won, then the presenter reads it. Both versions keep all remaining attempts.

## Run in Unity

1. Install **Unity 6000.3.25f1**. In Unity Hub choose **Add project from disk** and select one folder inside [Variants](Variants), for example **Variants/V2-Lightweight**. The repository root is a directory of projects.
2. Open **Assets → TreasureHunt → Scenes → Main**. Select a 9:16 Game view, press **Play**, then **Start Game**.
3. Try **A → B → A** in under two seconds. The last A gets a full timer. The previous taps cost nothing. Tap that A again and the timer keeps running.
4. For a guaranteed win, set **Chest Count** and **Max Attempts** to 1 in **Configs → GameSettings** before Play. Restart while the prize is flying. The full balance carries into the next round.

V1 and V2 use Unity packages only. V3 and V4 need Git and internet on the first import for UniTask and VContainer. V4 also gets R3 from OpenUPM. All four projects include their own assets and lock files.

**Build.** In **File → Build Profiles**, select **Windows → Build and Run**. For an APK, switch to **Android**, turn **Build App Bundle** off, build and install the APK on a device. Install the corresponding target module in Unity Hub first. All variants currently share the same Android application ID, so installing another variant can replace the previous one.

## What changes when two chests can open at once?

The default is one active opening in every version. The [parallel opening experiment](Docs/ParallelOpenings/README.md) adds a configurable limit on separate copies and includes optional patches for V1, V3 and V4. The same change touched **3, 5, 7 and 20 runtime C# files** respectively.

The single controller kept this edit local. V2 isolated the result rules. V3 reused the individual timer unchanged. V4 made the single-opening assumption explicit in commands, state transitions and queries. The [comparison](Docs/Comparison/README.md) covers the cost of those choices, the differences between the two UI systems, and measurements from the Windows players.

## Verification

V1 keeps its [manual checklist](Variants/V1-Monolith/README.md#verify-in-play) next to the controller walkthrough. V2 tests the round and its cancellation in EditMode. V3 and V4 also exercise the scene. Open **Window → General → Test Runner** in V2–V4 to run the available suites.

| Tests in each project | V1 | V2 | V3 | V4 |
| --- | ---: | ---: | ---: | ---: |
| EditMode | — | [6](Variants/V2-Lightweight/Assets/Tests/EditMode) | [10](Variants/V3-Original/Assets/Tests/EditMode) | [11](Variants/V4-Overengineered/Assets/Tests/EditMode) |
| PlayMode | — | — | [4](Variants/V3-Original/Assets/Tests/PlayMode) | [5](Variants/V4-Overengineered/Assets/Tests/PlayMode) |

The baseline projects include 36 automated cases in total. Separate Windows player runs checked switching, pause, payout and restart. All four variants built for Windows x64 and Android ARM64. See the [APK sizes and Windows runs](Docs/Comparison/README.md#android-builds) for the measurement conditions and limits.

## About the experiment

I chose the four approaches, the UI split, and the behavior to compare. Codex implemented the additional versions, wrote and ran tests, and prepared the comparisons. The first uGUI scene hid the attempts panel even though its text had the correct value. A visual check caught it. The manual check now includes the visible attempts counter after a switch and a pause. Claude later reviewed all four versions, moved V2's timer out of the game class and added its cancellation tests. It also replaced the legacy uGUI text in V1 and V2 with TextMeshPro.

[Original design decisions and AI use](Variants/V3-Original/README.md#how-i-used-ai) · [Lilita One font license](Variants/V3-Original/Assets/TreasureHunt/Art/OFL.txt) · [License](LICENSE)
