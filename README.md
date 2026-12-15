# Meteor Incoming, Mashiro! (hand-written version)

Final Jam project for EGAM-302 Game Development 4 at ArtCenter, Fall 2026.

A meteor is about to hit, and Mashiro the little dinosaur has three minutes to save as many eggs as she can. Carry eggs back to Michelle's camp, fight off the swarm, and get back inside the shield before the sky falls.

**Play in the browser:** https://xiashuozsr.itch.io/meteorincomingmashirofinalver

Engine: Unity 6000.3.7f1

## Scripts

All 12 gameplay scripts in `Scripts/` were written by hand (615 lines in total).

| Script | Lines | What it does |
|---|---|---|
| `PlayerAttack.cs` | 105 | Roar, Dino Bite, aiming at the mouse |
| `Progress.cs` | 82 | XP, level-ups, upgrades, camp upgrades |
| `GameManager.cs` | 74 | Start, countdown, endings |
| `EggBasket.cs` | 67 | Picking up and delivering eggs, arrow to the nearest egg |
| `Enemy.cs` | 55 | Chasing, knockback, Sakiko's charge |
| `EnemySpawner.cs` | 45 | Spawning enemies |
| `PlayerHealth.cs` | 44 | Hearts and shield |
| `PlayerController.cs` | 41 | Movement and sprint |
| `CampGuard.cs` | 33 | Michelle defends the camp |
| `CameraFollow.cs` | 28 | Camera follow |
| `Harzard.cs` | 23 | Meteor damage and landing spot |
| `Effects.cs` | 18 | Hit and defeat effects |

## How AI was used

- I wrote every gameplay script myself. I used AI as a tutor: I asked how a feature could be approached, it explained with small unrelated examples, and it reviewed what I wrote.
- AI tools were used for 3D models, art, visual effects (built as editor animations) and scene setup.

## Credits

- Music: "Call to Adventure" by Kevin MacLeod (incompetech.com), licensed under CC BY 4.0.
- Fan game. BanG Dream! characters belong to Bushiroad. Not for commercial use.

This repository contains the scripts only. The full Unity project (models, art, audio) is not included.
