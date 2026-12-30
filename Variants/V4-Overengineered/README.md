# V4 · Overengineered

[All four versions](../../README.md) · [Compare with V3](../V3-Original/README.md) · [Start with the mediator](Assets/TreasureHunt/Scripts/Application/GameMediator.cs)

**What does a single tap cost in layers?** This version deliberately gives nine chests a domain model, a hierarchical state machine, command and query handlers, a simulated backend and reactive UI bindings. Try switching A → B → A. Both A taps refer to the same chest. Only the last operation can change the round.

## Run this version

1. Add **this folder** to Unity Hub. Use **Unity 6000.3.25f1** with Git available. The first import needs access to GitHub and OpenUPM.
2. Open [Main.unity](Assets/TreasureHunt/Scenes/Main.unity), choose a portrait Game view and press **Play**. The fake backend waits one frame. Once Start Game is enabled, select a chest.
3. Switch before the two-second timer expires. The old chest closes for free. A completed miss costs one of three attempts. A win credits the wallet before the animation begins.
4. In **File → Build Profiles**, select Windows and **Build and Run**, or switch to Android, turn **Build App Bundle** off and choose **Build**. Copy the APK to your device and install it.

[The manifest](Packages/manifest.json) pins UniTask 2.5.10 and VContainer 1.17.0 from Git, plus R3 1.3.1 through OpenUPM. [The lock file](Packages/packages-lock.json) includes R3's transitive dependencies. R3 runs the board and progress subscriptions. Unity drives the frame clock.

## Follow one tap

```text
GameView → GameViewModel → GameMediator → SelectChestHandler
                                             │
                            GameRound ←───────┤
                                             └─→ ChestOpeningService
                                                      │
                                             completed timer
                                                      ↓
GameMediator ←─────────────────────────────────────────┘
     └─→ CompleteOpeningHandler → GameRound → RoundWon → RewardPipeline → Wallet
              ↓
      after a successful change
              ↓
RoundEventBus → GameViewModel → ReadBoard → BoardSnapshot
                     └─→ R3 → GameBinding → GameView
```

| Question | Trace in the code |
| --- | --- |
| Where is everything created? | [GameScope](Assets/TreasureHunt/Scripts/Bootstrap/GameScope.cs) owns the scene lifetime. [GameInstaller](Assets/TreasureHunt/Scripts/Bootstrap/GameInstaller.cs) wires the mediator, handlers, wallet and repository. |
| Which tap is valid? | [SelectChestHandler](Assets/TreasureHunt/Scripts/Application/Handlers/SelectChestHandler.cs) asks the [round aggregate](Assets/TreasureHunt/Scripts/Domain/Gameplay/GameRound.cs) first. The [specification](Assets/TreasureHunt/Scripts/Domain/Specifications/AvailableChest.cs) excludes an invalid index, a resolved chest and the active chest. Rejected taps leave the running timer alone. |
| What prevents a late reveal? | [ChestOpeningService](Assets/TreasureHunt/Scripts/Application/Opening/ChestOpeningService.cs) removes the old operation before cancelling it. Cancellation can resume waiting code immediately. Completion checks object identity before sending [CompleteOpening](Assets/TreasureHunt/Scripts/Application/Commands/CompleteOpening.cs). |
| When is a prize paid? | [CompleteOpeningHandler](Assets/TreasureHunt/Scripts/Application/Handlers/CompleteOpeningHandler.cs) receives a [RoundWon](Assets/TreasureHunt/Scripts/Domain/Events/RoundWon.cs) event from the aggregate. [RewardPipeline](Assets/TreasureHunt/Scripts/Application/Rewards/RewardPipeline.cs) dispatches by ID. The configured handler checks the payout bounds and credits the [wallet](Assets/TreasureHunt/Scripts/Domain/Rewards/Wallet.cs). |
| What does the UI observe? | The mediator publishes one notification through [RoundEventBus](Assets/TreasureHunt/Scripts/Infrastructure/Events/RoundEventBus.cs) after an accepted command. [GameViewModel](Assets/TreasureHunt/Scripts/Presentation/ViewModels/GameViewModel.cs) queries a new [snapshot](Assets/TreasureHunt/Scripts/Application/Queries/BoardSnapshot.cs). [GameBinding](Assets/TreasureHunt/Scripts/Presentation/Bindings/GameBinding.cs) updates UI Toolkit. A separate progress stream avoids copying the board every frame. |

## State hierarchy

[RoundStateMachine](Assets/TreasureHunt/Scripts/Domain/StateMachine/RoundStateMachine.cs) looks for transitions on the leaf first and then its parent.

- **Playing** contains Ready and Opening. Both inherit Select. Only Opening handles Cancel, Miss, LastMiss and FindTreasure. An opening chest stays closed in the resolved chest array.
- **Finished** contains Won and Lost. Neither accepts another reveal. Start Game creates a fresh aggregate in the [in-memory repository](Assets/TreasureHunt/Scripts/Infrastructure/Persistence/InMemoryRoundRepository.cs). The wallet lives until the scene closes.

Pausing the application cancels an active timer and finishes any reward display. The full balance is already in the wallet. The next selection gets the full configured duration.

## Configuration and extension points

Edit [GameSettings](Assets/TreasureHunt/Configs/GameSettings.asset) before Play. Defaults are nine chests, three attempts and two seconds. Both rewards have equal odds. Coins pay 50–500 and Gems pay 1–15, inclusive.

- **Add a currency.** In [Currencies](Assets/TreasureHunt/Configs/Currencies), use **Create → Treasure Hunt → Reward**. Give it a unique ID, name and icon. Pack the icon into [Gameplay](Assets/TreasureHunt/Art/Gameplay.spriteatlasv2). Add the definition and range to the settings list. The wallet, handler and counter follow the configured ID on the next launch.
- **Change the source.** [FakeConfigBackend](Assets/TreasureHunt/Scripts/Infrastructure/Backend/FakeConfigBackend.cs) returns a local document after one frame. [ConfigPipeline](Assets/TreasureHunt/Scripts/Application/Configuration/ConfigPipeline.cs) constructs the validated [GameConfig](Assets/TreasureHunt/Scripts/Domain/Configuration/GameConfig.cs). A network implementation could replace [IConfigBackend](Assets/TreasureHunt/Scripts/Application/Ports/IConfigBackend.cs). Artwork remains local. There are no network requests or persistent balances.
- **Change the odds.** Replace [UniformRewardPolicy](Assets/TreasureHunt/Scripts/Domain/Policies/UniformRewardPolicy.cs) in GameScope. The handler and renderer still use the same prize value.

## What the extra layers buy and cost

The [domain assembly](Assets/TreasureHunt/Scripts/Domain/TreasureHunt.Domain.asmdef) has no engine references. The [application assembly](Assets/TreasureHunt/Scripts/Application/TreasureHunt.Application.asmdef) depends on the domain and UniTask. Unity adapters own scene setup, frame timing and presentation. These boundaries make dependency changes explicit.

The cost is easy to see when tracing a tap. Even an empty chest goes through a command, a handler, the state machine, an event, a query and a binding. A board change allocates a snapshot and a view model. One handler instance per currency and nine extra transitive packages for two reactive streams are deliberate costs in this experiment.

## Verify

Run both tabs in **Window → General → Test Runner**.

- [EditMode](Assets/Tests/EditMode/GameMediatorTests.cs) controls time and random choices. It covers stale completions, pause, final states, reward limits and the snapshot observed after a win.
- [PlayMode](Assets/Tests/PlayMode/MainSceneTests.cs) opens Main with the default fake backend and with injected providers. It covers delayed startup, unloading, unknown IDs, a single Gems counter, switching and resuming.

The artwork and UI use the same assets as V3. The font is [Lilita One](Assets/TreasureHunt/Art/OFL.txt) by Juan Montoreano.
