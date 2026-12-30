# Working on Treasure Hunt

Open this folder in Unity 6000.3.25f1. Start from `Assets/TreasureHunt/Scenes/Main.unity`. Keep the standalone game independent of other projects.

- Read the README. Keep runtime code in `Assets/TreasureHunt/Scripts`, grouped by feature. Keep tests under `Assets/Tests`. Move assets with their .meta files.
- Wire dependencies in GameScope. Keep service interfaces beside their implementations. Use plain classes by default and reserve `sealed` for a specific reason.
- Keep the rules in plain C#. GameRound owns attempts and resolved chests. Only the active operation identifies the opening chest.
- Switching chests and pausing both cancel the current opening for free. Never grant a prize for a rejected reveal.
- Keep balance changes independent of UI animation. Use stable reward IDs to join rules to artwork.
- Run both EditMode and PlayMode tests after gameplay changes. Exercise switching, pausing, winning, losing and restarting after UI changes.
- Report what was checked. Keep generated builds, logs and temporary tools out of version control.
