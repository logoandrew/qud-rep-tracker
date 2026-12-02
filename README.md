# Reputation Tracker

A Caves of Qud mod. Logs every change to your faction reputation and charts it over time in a page you open in your
browser. Each change records the turn, the amount, and the reason the game gave ("for killing
Svardym", "Because they admire Warden Yrame").

The history is saved inside your game save, so each character has their own, and returning to a
Roleplay checkpoint rewinds the history along with the game.

## Install

- **Steam Workshop:** [subscribe on the Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849774606), then enable "Reputation Tracker" in the game's Mods menu.
- **By hand:** copy the `QudRepTracker` folder (from `mod/` in this repo) into your Mods folder:

| System  | Mods folder |
|---------|-------------|
| macOS   | `~/Library/Application Support/com.FreeholdGames.CavesOfQud/Mods/` |
| Windows | `%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Mods\` |
| Linux   | `~/.config/unity3d/Freehold Games/CavesOfQud/Mods/` |

The mod is a script mod with no Harmony patches. It works with existing saves; history starts
from the turn you first load the save with the mod on.

## Open the page

When you start or load a game, the message log shows a cyan line: **Reputation Tracker: open ... in
a browser**, with the file's location. Open that file (`rep.html`) in any browser and leave the tab
open. It updates on its own every few seconds while you play.

| System  | Page location |
|---------|---------------|
| macOS   | `~/QudRepTracker/rep.html` |
| Windows | `Documents\QudRepTracker\rep.html` (your Documents folder may be inside OneDrive) |
| Linux   | `~/QudRepTracker/rep.html` |

Tip: bookmark the page. It is the same file for every character.

## Using the page

- **Chart.** Shows the 15 factions whose opinion of you has moved most, plus every faction that
  changed in the latest round. The latest round is in color; everything else is gray. The shaded
  bands are the game's attitudes (despised, disliked, indifferent, favored, loved).
- **By change / by turn.** "By change" gives each turn where reputation moved one step, so long
  quiet stretches don't flatten the chart. "By turn" spaces changes by game time.
- **Choosing factions.** Click a faction in Standing to add or remove it from the chart. Click a
  line or its label to remove it. A faction that changes again comes back on its own.
  "Reset chart" returns to the default.
- **Standing.** Every faction with your current reputation and attitude. Filters hide indifferent
  or unchanged factions.
- **Recent changes.** The full log, newest first, with the reason for each change.
- Your chart choices and filters are remembered per character in that browser.

## Good to know

- **Checkpoints rewind the history.** Going back to a checkpoint, or quitting without saving,
  removes changes you no longer have.
- **"No cause recorded".** A few reputation changes don't go through the game's usual route. The
  mod catches these with a check every 10 turns, so they show no reason and the turn of the check
  rather than the exact turn.
- **Removing the mod.** Loading a save that used it shows a one-time "Missing mods" warning. Play
  continues normally; after you save and reload, the warning is gone.
- **Errors.** If something goes wrong, the message log shows one red line and the details go to
  the game's `Player.log`.

## Tested platforms

Tested on **macOS only**. Windows and Linux should work: the mod uses the same approach as
Qud HUD, which runs on both. But neither has been tested yet. Reports are welcome.

**Linux with a Flatpak browser** (for example Firefox on Bazzite or Steam Deck desktop mode): the
sandbox can stop the page from reading its data file, so it never fills in. The page detects this
and shows the fix at the top. In short, run once:

```bash
flatpak override --user --filesystem=~/QudRepTracker:ro org.mozilla.firefox
```

Use your browser's ID from `flatpak list --app` if it isn't Firefox. Then restart the browser and
open the page by typing `file:///home/<you>/QudRepTracker/rep.html` in the address bar instead of
opening it from a file manager.

## Credits

Inspired by [Qud HUD](https://github.com/virtualbeck/qud-hud) by virtualbeck, whose
file-and-browser design and cross-platform fixes this mod follows.

## License

MIT. See [LICENSE](LICENSE).

## For developers

- `mod/QudRepTracker/` is the shipped mod. `RepTracker.cs` holds all the logic;
  `RepTrackerPage.cs` is generated from `page/index.html`, so edit the HTML instead.
- `./scripts/build.sh` regenerates the page file and compile-checks against the game's DLLs
  (needs the .NET SDK; set `QUD_MANAGED` if the game isn't at the default Steam path).
- `python3 scripts/fake_data.py <1-4> <folder>/rep_data.js` writes test data for working on the
  page without the game.
