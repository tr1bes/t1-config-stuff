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

1. Copy the folders you want from `Modules` into `config\Modules` in your Tribes folder.
2. Take out other HUDs that show the same things.
3. Press K in the game and untick the default HUDs these replace.

The Retro Nova set, `NovaAmmo` and `ChainAmmo` were tested in a private match with light armor. `AmmoHud` and the effects are earlier work and have not been retested. Not tested yet on an online server.

## Credits

- The weapon icons in `Rack` come from an HD weapon icon pack. The author is unknown, and the MIT license here does not cover them. If they are yours, open an issue to be credited or have them removed.
- The lettering is Chakra Petch, under the SIL Open Font License (`Modules/ChainAmmo/OFL.txt`).
