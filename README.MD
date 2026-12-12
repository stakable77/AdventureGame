# Adventure Game

A text-based dungeon adventure written in C# (.NET 10) for COMP2400. The player explores connected rooms, picks up items, opens a locked door, pulls a lever, defeats a Goblin, and opens a treasure chest to win. A Grue punishes careless actions in the dark.

## Requirements

- .NET 10 SDK
- Git

## Clone, build, test and run

```cmd
git clone https://github.com/stakable77/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

## Commands

| Command | What it does |
|---|---|
| `GO <direction>` | Move NORTH, SOUTH, EAST or WEST. |
| `LOOK` | Show the current room. |
| `TAKE <item>` / `DROP <item>` | Pick up or drop an item. |
| `INVENTORY` | List the items you carry. |
| `USE <item> [ON <target>]` | Use a carried item (Lamp, Potion, Weapon). |
| `OPEN <object>` | Open a door or chest (needs the right key if locked). |
| `INTERACT <object>` | Use a mechanism such as the Lever. |
| `QUIT` | End the game. |

## Winning route

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
LOOK
TAKE TREASURE
```

## Other play paths (use a fresh game for each)

- **Grue defeat:** `GO EAST`, `GO NORTH`, then any well-formed command (for example `LOOK`) without a lit Lamp.
- **Safe retreat from the dark:** `GO EAST`, `GO NORTH`, `GO SOUTH`, `QUIT`.
- **Goblin defeat:** follow the winning route through `INTERACT LEVER`, then `GO NORTH`, `GO EAST`, `GO EAST` (without the Weapon).
- **Voluntary quit:** `QUIT` at any time.

## Project structure

```text
AdventureGame.slnx
src/AdventureGame/            Game source code (rooms, player, items, commands, creatures)
tests/AdventureGame.Tests/    xUnit test project
RTM.MD                        GDD requirements traceability matrix
```

## Repository history

The game was built incrementally, one lesson per branch and commit:

| Branch | Lesson |
|---|---|
| `lesson-01` | Dungeon and Player |
| `lesson-02` | Items, Take, Drop and Inventory |
| `lesson-03` | Darkness and Grue |
| `lesson-04` | Command Refactoring |
| `lesson-05` | Lamp |
| `lesson-06` | Doors, Keys and Locks |
| `lesson-07` | Levers and World State |
| `lesson-08` | Goblins |
| `lesson-09` | Potions and Weapons |
| `lesson-10` | Treasure Chests and Victory |

The final version is on the `main` branch.
