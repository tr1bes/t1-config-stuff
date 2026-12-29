# t1-config-stuff

HUDs and a game for Starsiege: Tribes 1.40.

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

Pick one ammo HUD: `Eclipse`, `NovaAmmo` or `ChainAmmo`.

## KillCard

A small card when you get a kill: who, with what, your streak, and your player dancing. It looks best with [FontLoader](https://github.com/tr1bes/fontloader); without it the game's own fonts are used. `KillCard::Show("PlayerName", "Disc");` in the console shows one without a kill.

## FlappyBird

Flappy Bird, playable inside Tribes. Copy both the `FlappyBird` folder and `flappybird.acs.cs`.

## Install

1. Copy the folders you want from `Modules` into `config\Modules` in your Tribes folder.
2. Take out other HUDs that show the same things.
3. Press K in the game and untick the default HUDs these replace.

The HUDs were tested in a private match with light armor. Not tested yet on an online server.

## Credits

- The weapon icons in `Rack` come from an HD weapon icon pack. The author is unknown, and the MIT license here does not cover them. If they are yours, open an issue to be credited or have them removed.
- The lettering is Chakra Petch, under the SIL Open Font License (`OFL.txt` in `ChainAmmo` and `KillCard`).
- Flappy Bird is a game by Dong Nguyen (dotGears). The bird, pipe and screen pictures follow the original game, and the MIT license here does not cover them.
