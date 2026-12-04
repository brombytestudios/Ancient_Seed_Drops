# Ancient Seed Drops

BepInEx plugin for Valheim: felled Ancient Trees have a chance to drop Ancient Seeds.

## Features

- Hooks `TreeBase.SpawnLog`, which Valheim calls once when a tree is felled, and rolls the drop there.
- Default tree is `SwampTree1` (the Ancient Tree of the Swamp, also grown from the Ancient Sapling of PlantEverything). More tree prefabs can be added as a comma-separated list.
- Chance per felled tree, minimum and maximum amount are configurable.
- The dropped item prefab is configurable (default `AncientSeed`).
- Seeds are placed at the trunk like Valheim's own loot.
- If the tree prefab or the hooked method is not found, the plugin logs a warning and does nothing.

## Requirements

- Valheim with BepInEx.

## Installation

Put the DLL into `BepInEx/plugins/Ancient_Seed_Drops/`.

Install on the server and on every player: the roll runs on the client that owns the tree, usually the player who fells it.

## Configuration

`BepInEx/config/senfdeckel.ancientseeddrops.cfg` (descriptions in the file are in German):

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Drops | Enabled | true | Felled trees from the list drop seeds |
| Drops | Trees | SwampTree1 | Tree prefab names, comma separated |
| Drops | Item | AncientSeed | Prefab name of the dropped item |
| Drops | Chance | 0.5 | Chance per felled tree (0 to 1) |
| Drops | Amount min | 1 | Minimum amount when the chance hits (1 to 20) |
| Drops | Amount max | 2 | Maximum amount when the chance hits (1 to 20) |

## Building

C# 5, compiled with `csc` from .NET Framework 4 via `Build-AncientSeedDrops.ps1`. The script expects a local Valheim dedicated server with BepInEx next to the Tools folder; adjust the paths to build elsewhere.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or redistribute it.
