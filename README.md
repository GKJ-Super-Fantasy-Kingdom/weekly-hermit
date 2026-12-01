# Weekly Hermit

Meet the Hermit on Day 2 as usual, then get another chance to recruit every seven days in a standard kingdom run. The first return visits are on **Days 9, 16 and 23**.

**Unreleased changes in 0.1.7.** This build adds repeat scheduling, a recruit choice limit, and updated card feedback. These changes are available in the local candidate.

## Installation

Get the released mod from [Thunderstore](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/WeeklyHermit/).

1. In Thunderstore Mod Manager or [r2modman](https://thunderstore.io/c/super-fantasy-kingdom/p/ebkr/r2modman/), select **Super Fantasy Kingdom** and install **WeeklyHermit** by **GKJ** with both required packages, [BepInExPack](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/BepInExPack/) and [HideManagerGameObject_Config](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/HideManagerGameObject_Config/).
2. Launch with **Start modded**.

### Configuration

Edit `BepInEx/config/gkj.superfantasykingdom.weeklyhermit.cfg` in the modded profile after its first launch.

| Section | Setting | Default | Values |
| --- | --- | --- | --- |
| `[Schedule]` | `EnableRepeatVisits` | `true` | Set to `false` to keep only the game's own Hermit schedule. |
| `[Schedule]` | `IntervalDays` | `7` | 1–365 days between repeat visits. |
| `[Schedule]` | `FirstReturnDay` | `0` | `0` uses Day 2 plus the interval. Choose 3–365 to set the first repeat date. Values 1 and 2 use automatic timing. |
| `[Recruitment]` | `RecruitChoices` | `3` | 1–3 eligible recruits at each repeat visit, including rerolls. Reroll is available when at least one more eligible recruit exists and you can pay the displayed cost. |

Restart the game after editing the file. The schedule is checked at dawn, including when you Continue. Each repeat offer keeps the choice limit it had when it opened, including on reroll. An existing config keeps its interval, and a resolved visit stays resolved when you Continue from the saved decision.

[Support GKJ Games on Ko-fi](https://ko-fi.com/gkj_games)

## Features

- Choose from up to three eligible recruits from other kingdoms. The Hermit respects your unlocks and banishes and normally offers units you do not already own.
- Compare each recruit’s role and attack style above its quote. Native icons appear when they fit. Hover or move controller focus to see which recruit will receive your selection.
- Inspect a card before choosing. You can reroll for the displayed cost when enough candidates remain, or decline and keep playing.
- Finish the current visitor first. The Hermit waits through dialogue, cutscenes, and open or minimized merchant screens. If the map stays busy until day end, the visit expires and the next regular date still applies.
- Reloading the same dawn with the same eligible units reproduces the opening offer. If no units qualify, the Day 2 conversation still happens and the Hermit leaves without opening recruitment.

## How to Use

1. On a return day, finish any other encounter and return to the map. The Hermit’s recruitment screen opens automatically.
2. To inspect a recruit, click the scroll above its card. On a controller, use the **D-pad** to focus the scroll and press **A** on an Xbox controller. Press **B** to return to the same recruit.
3. Click the card to recruit, or confirm the focused card with **Enter** on a keyboard or **A** on an Xbox controller. Place the recruit using the game’s usual placement controls. To pass for the day, select **No, thanks!** and confirm.
4. If another mod adds a price, select **Buy** for that unit. After inspecting, controller focus returns to Buy if you can afford it, or to the decline button otherwise.

## Compatibility

This release was checked in the combined Human and Undead lineup on Super Fantasy Kingdom **0.8.071** (Steam build 27039786).

- Built against Super Fantasy Kingdom **0.8.070**. The screenshots show the default three-card layout from an earlier build.
- [Daily Caravan](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/DailyCaravan/) and the Hermit can share a dawn. The Hermit waits for another active or minimized visitor to finish.
- [Visitor Calendar](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/VisitorCalendar/) can show actual visits. A calendar build that reads only `IntervalDays` may still forecast repeat dates when repeats are disabled or an explicit first return is set.
- The Hermit uses the game’s active recruit pool. Banned, jailed, locked, or removed units stay out of offers, including with [Unlimited Jail](https://thunderstore.io/c/super-fantasy-kingdom/p/ownlyme/UnlimitedJail/). An owned unit can rank up only when both the Hermit and merchant allow it.
- Challenges keep their own Hermit schedule.
- These community mods can share the same profile. [Achievement Enabler](https://thunderstore.io/c/super-fantasy-kingdom/p/ownlyme/AchievementEnabler/), [Bakery Uses Wheat](https://thunderstore.io/c/super-fantasy-kingdom/p/ownlyme/BakeryUsesWheat/), [More Relics](https://thunderstore.io/c/super-fantasy-kingdom/p/ownlyme/MoreRelics/), [Right Click Skip](https://thunderstore.io/c/super-fantasy-kingdom/p/ownlyme/RightClickSkip/), and [Tavern Food Priorities](https://thunderstore.io/c/super-fantasy-kingdom/p/ownlyme/TavernFoodPriorities/).

## Screenshots

![Human Weekly Hermit recruitment at 1× with three recruit cards, role icons, and the Reroll and decline buttons.](docs/screenshots/current/human-hermit-1x.png)

Human at 1×. Compare the role and attack style on each card before choosing.

![Undead Weekly Hermit recruitment at 1.5× with Archer, Cyclops, and Runescribe above a disabled Reroll button.](docs/screenshots/current/undead-hermit-1p5x.png)

Undead at 1.5×. The role and attack labels fit beside the native keyword panel, and Reroll is unavailable.

## Development

Set the build inputs in the [contributor guide](CONTRIBUTING.md#build-and-test) before running the build or package commands.

Build the [mod project](WeeklyHermit.csproj) against the installed game and BepInEx profile. Set the MSBuild properties documented in the project when your install paths differ. See the [tests](tests) for available checks.

~~~powershell
dotnet build WeeklyHermit.csproj -c Release
python package.py
~~~

The [Thunderstore player guide](thunderstore/README.md) supplies the packaged README.

### Visitor Calendar Integration

Read these BepInEx entries from the loaded plugin with GUID `gkj.superfantasykingdom.weeklyhermit`. All three use the `Schedule` section. `EnableRepeatVisits` is a Boolean with legacy fallback `true`. `IntervalDays` is an integer from 1 to 365. `FirstReturnDay` is an integer with legacy fallback `0`.

Forecast repeats only when Weekly Hermit is loaded, repeats are enabled, and the run is outside a Challenge. Let `first` be `FirstReturnDay` for values 3–365 and `2 + IntervalDays` otherwise. A repeat date satisfies `day >= first && (day - first) % IntervalDays == 0`. Keep the native appointment and observed visits on their existing paths. A forecast can still be skipped in play if the pool is empty, another visitor occupies the map all day, or Continue restores a resolved decision.

## Contributing

See the [contributing guide](CONTRIBUTING.md) for workflow and issue reports.

## License and Credits

See the [repository license](LICENSE) for the mod code. Game assets retain their respective ownership.
