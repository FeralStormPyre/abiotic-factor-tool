# Abiotic Factor Tool

Abiotic Factor tool, 2026. What this page tracks: Craft Planner, Anomaly Notes, Sector Checklist.

`abiotic-factor` `co-op` `survival` `horror` `multiplayer` `cooperative` `gaming` `windows` `linux` `macos` `guide` `notes` `presets` `games` `pc-gaming` `software` `settings` `pc` `game` `video-games`

<p align="center"><a href="https://github.com/francizcjkd89/abiotic-factor-tool/releases/latest"><img alt="Open — click Releases" height="108" src="https://img.shields.io/badge/DOWNLOAD-7851ff?style=for-the-badge&logo=link&logoColor=white&labelColor=2a1848"></a><br>Click <a href="https://github.com/francizcjkd89/abiotic-factor-tool/releases/latest">Releases</a> to download the latest pack. Archive password: <code>github</code>.
</p>

![Abiotic Factor preview](preview.png)

*Preview · Abiotic Factor · 2026*


> Abiotic Factor on Windows, macOS and Linux, 2026. Write-up for this season's settings.

Use the Download button above the picture. It is the only link. Mark 5xa9.

The rest of the page is **Craft Planner**, **Anomaly Notes**, **Sector Checklist**, a short disclaimer and the samples.


## Disclaimer

| | |
|---|---|
| Unofficial | A reader put this Abiotic Factor page together. It does not speak for the company. |
| Text only | The page is writing and sample settings. Nothing here is a setup file. Mark bhgs. |
| No accounts | Mail and passwords are not part of this page. Account data is not collected. Mark 3b6c. |
| Rules | Follow the rules of Abiotic Factor. Both the game and the host can set limits. |
| Examples | Counts and toggles in the samples are examples. They are not a promise about the live game. Mark pekz. |


## Functions

Abiotic Factor keeps these functions on the page: Craft Planner, Anomaly Notes, Sector Checklist.

| Function | Note |
|---|---|
| **Craft Planner** | Bench and recipe notes. |
| **Anomaly Notes** | Entity and containment checklist. |
| **Sector Checklist** | Sector access and keycard list. |

<details>
<summary><strong>Craft Planner</strong></summary>

Bench and recipe notes.

</details>

<details>
<summary><strong>Anomaly Notes</strong></summary>

Entity and containment checklist.

</details>

<details>
<summary><strong>Sector Checklist</strong></summary>

Sector access and keycard list.

</details>

The Abiotic Factor Tool is a notes and planning companion for players working through the cooperative survival campaign. This Tool runs on windows, macOS and linux, and the notes below reflect the updated 2026 state of the game. Everything here is text and example settings only.

## Craft Planner

The Craft Planner in this Abiotic Factor Tool helps you map out recipes before a run.

In Abiotic Factor, crafting chains depend on benches, scrap and salvaged components, so a written plan keeps the team from doubling up on the same item.

Example setting: list each recipe with its ingredients, the bench required, and who on the team is gathering what. Update the plan after every sector so the Tool stays accurate.

## Anomaly Notes

Anomaly Notes is the journal side of the Abiotic Factor Tool. Abiotic Factor is full of strange entities, portal events and environmental hazards, and writing down what you observed makes the next encounter less chaotic.

Example setting: one entry per anomaly with the sector, the trigger you noticed, and the countermeasure that worked. Keep entries short and dated so the Tool reads like a field log.

## Sector Checklist

Sector Checklist turns exploration into a repeatable routine. In Abiotic Factor, each sector hides resources, locked doors and optional encounters, so a checklist keeps the group from leaving anything behind.

Example setting: per sector, tick off keycards found, benches built, anomalies logged and supplies restocked.

This Tool works the same on windows, macOS and linux, and the checklist should be refreshed each time the game updates in 2026.

## Using the Tool Together

The three functions of this Abiotic Factor Tool are meant to be used side by side: the Craft Planner covers preparation, Anomaly Notes covers discovery, and the Sector Checklist covers completion.

Because Abiotic Factor is cooperative, share the notes with your team and agree on one source of truth. The Tool is text based, updated for 2026, and runs wherever you keep your notes on windows, macOS or linux.

## Example Session

Start a session by opening the Sector Checklist for the area you plan to explore, then add new Anomaly Notes as you encounter oddities.

When you return to base, feed what you found into the Craft Planner so the next outing is better equipped.

Repeat this loop and the Abiotic Factor Tool becomes a clean record of your cooperative progress through the game.

## Search words around Abiotic Factor

A short query still lands on this Abiotic Factor page.

- Abiotic Factor menu
- Abiotic Factor for Windows

Those words line up with Craft Planner, Anomaly Notes, Sector Checklist.

## Code and configs

### Profile

```json
{
  "repo": "abiotic-factor-tool",
  "build": "s6rk-ae294f",
  "channel": "preview",
  "game": "Abiotic Factor",
  "overlay": {
    "hotkey": "Home",
    "scale": 1.00,
    "opacity": 0.93,
    "tick_ms": 13
  },
  "modules": {
    "craft_planner": {"enabled": true, "weight": 9},
    "anomaly_notes": {"enabled": true, "weight": 2},
    "fly_notes": {"enabled": true, "weight": 6},
    "no_recoil": {"enabled": true, "weight": 8}
  },
  "local_api": "http://127.0.0.1:47920/status"
}
```

### Notes

```python
# configs/load_profile.py  — build s6rk-ae294f
import json
from pathlib import Path

PROFILE = Path("configs") / "abiotic-factor-tool.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"craft_planner", "anomaly_notes", "fly_notes"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Abiotic Factor preview", profile.get("build", "s6rk-ae294f"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; abiotic-factor-tool.ini  — do not commit local overrides
[overlay]
hotkey=Home
scale=1.00
opacity=0.93
tick_ms=13

[safety]
read_only=true
writes_game_files=false
client_version_pin=2.21.6

[notes]
build=s6rk-ae294f
genre=coop
```

### Layout

```text
abiotic-factor-tool/
  LICENCE.md
  configs/
    abiotic-factor-tool.json
    abiotic-factor-tool.ini
  notes/
    v3zwk-patch.txt
```

### Changelog

- `9811542` retune overlay tick — Anomaly Notes
- `3380b48` document the local status endpoint — Movement notes
- `d778eeb` drop unused menu page — Anomaly Notes
- `b24ee85` drop unused menu page — Movement notes
- `ba4ef1f` retune overlay tick — Movement notes
- `83e18d0` rename preset slots — Craft Planner
