# V2 · Lightweight

[All four versions](../../README.md) · [Previous · Monolith](../V1-Monolith/README.md) · [Next · Original](../V3-Original/README.md) · [Two-timer change](../../Docs/ParallelOpenings/README.md)

**Start at [GamePresenter](Assets/TreasureHunt/Scripts/GamePresenter.cs).** This scene component creates the game and reward service, connects the uGUI buttons, runs the frame timer and listens for board changes and progress updates. Follow a tap from [GameView](Assets/TreasureHunt/Scripts/Views/GameView.cs) into [TreasureHuntGame](Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntGame.cs). [GameRound](Assets/TreasureHunt/Scripts/Gameplay/GameRound.cs) decides the result.

## Run

Add **V2-Lightweight** to Unity Hub with **Unity 6000.3.25f1**. Open [Main](Assets/TreasureHunt/Scenes/Main.unity), choose a portrait Game view and press **Play → Start Game**. The [manifest](Packages/manifest.json) uses only Unity packages.

For Windows, choose **File → Build Profiles → Windows → Build and Run**. For an APK, switch to **Android**, leave **Build App Bundle** off, build, copy the APK to your device and install it.

## Follow a tap

```text
GameView → GamePresenter → TreasureHuntGame.SelectChestAsync
             ↑                         │
             │ progress                ├─ await the timer passed in by GamePresenter
             │                         ├─ GameRound.TryReveal
             │                         └─ RewardService.Grant on a win
             └──────── Changed after the result ─────────┘
```

The presenter awaits a C# `Task`. It also passes the game its timer, a method that calls Unity's built-in `Awaitable.NextFrameAsync` and reports progress each frame. The game itself has no Unity references, so a test can pass in a timer of its own. Selecting another eligible chest cancels the current wait. Each opening has its own cancellation token source. In A → B → A the game checks the source before revealing the chest, so only the last A can finish.

## Follow the round

Each new round starts in [RoundState.Playing](Assets/TreasureHunt/Scripts/Gameplay/RoundState.cs). The game tracks the opening chest separately. While the timer runs, `GameRound` still considers that chest closed.

| Action | Result |
| --- | --- |
| Switch chests or pause | Stay in `Playing`. Keep all remaining attempts. |
| Reveal an empty chest | Spend one attempt. The final miss changes the state to `Lost`. |
| Reveal the treasure | Change the state to `Won`. Keep the remaining attempts and credit the prize. |
| Choose a chest after a win or loss | Ignore the tap. Start Game creates a new round. |

Only `GameRound.TryReveal` changes the state of an existing round. The presenter reads it to decide which buttons to enable and which message to show.

## Configuration

[GameSettingsSO](Assets/TreasureHunt/Scripts/Configuration/GameSettingsSO.cs) converts Inspector data into a [plain C# snapshot](Assets/TreasureHunt/Scripts/Configuration/GameConfig.cs) before the presenter enables play. The `SO` suffix marks Unity ScriptableObjects. [ChestSkinSO](Assets/TreasureHunt/Scripts/Configuration/ChestSkinSO.cs) supplies the chest sprites. [RewardDefinitionSO](Assets/TreasureHunt/Scripts/Configuration/RewardDefinitionSO.cs) supplies a currency ID, name and icon.

[RewardService](Assets/TreasureHunt/Scripts/Rewards/RewardService.cs) rolls a prize once per round and keeps balances in memory. A remote source would need an async startup step and a match between its IDs and the local art. [V3](../V3-Original/README.md) implements that boundary.

Try one chest and one attempt in [GameSettings](Assets/TreasureHunt/Configs/GameSettings.asset) for a guaranteed win. For a new currency, create a **Treasure Hunt → Reward** definition with an ID, name and icon. Add it to the list with an inclusive payout range, pack the sprite in [Gameplay](Assets/TreasureHunt/Art/Gameplay.spriteatlasv2) and restart Play.

## Verify

In **Window → General → Test Runner → EditMode**, run all six tests.

- [RoundTests](Assets/Tests/EditMode/RoundTests.cs) cover selecting an empty chest twice, winning on the last attempt and losing on the final miss.
- [OpeningTests](Assets/Tests/EditMode/OpeningTests.cs) cover A → B → A with late timers, pausing and tapping the same chest again.

The tests replace the real timer, so check it once in Play. Tap A → B → A within two seconds. Only the last A should show progress, with all three attempts intact. Pause the app before it finishes, return and check that the chest is closed.

## Text

All labels use TextMeshPro, which ships with Unity's uGUI package. The [font asset](Assets/TreasureHunt/Art/LilitaOne%20SDF.asset) is a static atlas with the printable ASCII characters and a few common symbols. A letter outside that set, for example in a new currency name, falls back to Liberation Sans. To include it, select the font asset, click **Update Atlas Texture**, add the characters and generate it again. The outline and shadow come from the three `LilitaOne SDF` materials next to it. `Assets/TextMesh Pro` holds Unity's standard TMP resources.

The font is [Lilita One](Assets/TreasureHunt/Art/OFL.txt) by Juan Montoreano.
