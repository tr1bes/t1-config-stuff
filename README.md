# t1-config-stuff

HUDs for Starsiege: Tribes 1.40.

## Retro Nova (full set)

These four go together:

| Folder | What it shows |
| --- | --- |
| `Eclipse` | Ammo and energy ring |
| `Rack` | Weapon list with ammo counts |
| `Vitals` | Armor and energy bars |
| `RetroNova` | Score, clock, flags, speed, flag news, kill ring, death screen |

`Vitals` has two styles. Type one in the console and the game remembers it:

- `Vitals::Style("wings");` puts the bars on either side of the ring
- `Vitals::Style("stack");` puts both bars in the bottom left corner

To turn off a piece of `RetroNova`, set it to `false` at the top of `RetroNova.acs.cs`.

## Other ammo HUDs

| Folder | What it shows |
| --- | --- |
| `NovaAmmo` | Starburst that loses its rays as you fire |
| `ChainAmmo` | Chaingun panel that throws a brass casing for every shot |
| `AmmoHud` | A colored bar for each ammo type you carry (an earlier one) |

Pick one ammo HUD: `Eclipse`, `NovaAmmo`, `ChainAmmo` or `AmmoHud`.

## Score screen

`NovaScore` replaces the Tab screen for Tribes 1.41. It also needs the `ns_` fonts from `base/fonts`.

- Both teams side by side, with score, clock and map
- Top gun, kills, deaths, caps and returns for each player, and a marker on the flag carrier
- Your own kills per death, best streak, flag grabs and top speed
- Click a player for their info. Press an option's number or click it

Numbers count from when you join. To get the original back, set `$NovaScore::Use = false;` at the top of `NovaScore.acs.cs`. The original also shows by itself below 860 pixels wide. The script has an optional ping column that only appears with a separate plugin, which is not in this repo.

## Effects and speed HUDs

| Folder | What it does | See it from the console |
| --- | --- | --- |
| `MidAirFX` | Shockwave on your crosshair when you land a mid-air | `MidAir::Show(30);` |
| `FlagBlow` | Big celebration when a flag is captured | `FlagBlow::Show("g", "PlayerName");` |
| `FlagFrame` | Lightning around the screen while you carry the flag | `FlagFrame::Start();` and `FlagFrame::Stop();` |
| `MatchIntro` | The two teams fly in and clash at the countdown | `MatchIntro::Show();` |
| `MapTitle` | Movie style map name when a map starts | `MapTitle::Show();` |
| `SpeedTrace` | Graph of your speed over the last 10 seconds | |
| `OdoHud` | Speed on rolling wheels, like a car's odometer | |

These have not been tested all together. `MapTitle` may cover `MatchIntro` if the countdown starts while it is showing.

## Install

1. Copy the folders you want from `Modules` into `config\Modules` in your Tribes folder. For `NovaScore`, also copy the files in `base/fonts` into `base\fonts`.
2. Take out other HUDs that show the same things.
3. Press K in the game and untick the default HUDs these replace.

The Retro Nova set, `NovaAmmo` and `ChainAmmo` were tested in a private match with light armor. `AmmoHud` and the effects are earlier work and have not been retested. `NovaScore` was tested in local games with up to 32 pretend players, on Linux only. Not tested yet on an online server.

## Credits

- The weapon icons in `Rack` and `NovaScore` come from an HD weapon icon pack. The author is unknown, and the MIT license here does not cover them. If they are yours, open an issue to be credited or have them removed.
- The lettering is Chakra Petch, under the SIL Open Font License (`Modules/ChainAmmo/OFL.txt`).
