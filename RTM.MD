# Requirements Traceability Matrix (RTM) — Adventure Game

Maps each GDD requirement (Lesson 00, section 10) to where it is implemented and where it is tested.
All source paths are under `src/AdventureGame/`; all test paths are under `tests/AdventureGame.Tests/`.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | Implemented | `Room.cs` (`Connect`, `GetNeighbor`); world built in `Program.cs`; tests: `RoomConnectionTests.cs`, `RoomTests.cs` | Entrance, Gallery, Archive, Storage, Workshop, Inner Hall. |
| AGB-FR-002 | Implemented | `Program.ShowRoom`, `LookCommand.cs`; tests: `GrueCommandTests.cs`, `TreasureChestTests.cs` | Shows description, exits, items, doors, mechanisms, creatures, container. |
| AGB-FR-003 | Implemented | `GoCommand.cs`, `Player.TryMove`, `Door.cs`; tests: `DoorTests.cs`, `PlayerTests.cs` | Closed doors block movement. |
| AGB-FR-004 | Implemented | `Player.TryMove` (unknown direction, no exit, closed door, Goblin guard); tests: `PlayerTests.cs`, `DoorTests.cs`, `GoblinTests.cs` | Player stays in the room and gets a message. Grue may interrupt first in darkness. |
| AGB-FR-005 | Implemented | `Room.IsLit`, `Program.HasLight`, `Program.ShowRoom`; tests: `DarknessStateTests.cs`, `LampTests.cs` | Archive is the dark room. |
| AGB-FR-006 | Implemented | Command-start Grue check in `Program.Main` (safe retreat, safe lamp reactivation); tests: `GrueCommandTests.cs` | Unknown/malformed commands are rejected safely; QUIT is safe. |
| AGB-FR-007 | Implemented | `Lamp.cs` (`Toggle`, `TryUse`); tests: `LampTests.cs`, `GrueCommandTests.cs` | Lamp must be carried to be used. |
| AGB-FR-008 | Implemented | `Room.Items`, `Room.PlaceItem`; tests: `RoomTests.cs` | |
| AGB-FR-009 | Implemented | `TakeCommand.cs`, `Player.TryTake`; tests: `TakeTests.cs` | |
| AGB-FR-010 | Implemented | `InventoryCommand.cs`, `Player.Inventory`, `Program.ShowInventory`; tests: `PlayerTests.cs` | |
| AGB-FR-011 | Implemented | `DropCommand.cs`, `Player.TryDrop`; tests: `TakeTests.cs`, `PlayerTests.cs` | |
| AGB-FR-012 | Implemented | `UseCommand.cs`, `Item.TryUse` (virtual); tests: `ItemUseTests.cs`, `ItemTests.cs` | `USE <item> [ON <target>]`. |
| AGB-FR-013 | Implemented | `Lamp.cs`, `Potion.cs`, `Weapon.cs`; tests: `ItemUseTests.cs` | Different item types override `TryUse`. |
| AGB-FR-014 | Implemented | `Door.cs` (locked Iron Door), `TreasureChest.cs` (locked chest), `Program.cs` setup; tests: `DoorTests.cs`, `TreasureChestTests.cs` | |
| AGB-FR-015 | Implemented | `OpenCommand.cs`, `IOpenable.cs`, `Door.TryOpen`, `TreasureChest.TryOpen`; tests: `DoorTests.cs`, `TreasureChestTests.cs` | Compatible key checked by reference; keys are not consumed. |
| AGB-FR-016 | Implemented | `Door.TryOpen`, `TreasureChest.TryOpen` ("already open"); tests: `DoorTests.cs`, `TreasureChestTests.cs` | |
| AGB-FR-017 | Implemented | `InteractCommand.cs`, `IInteractable.cs`, `Lever.cs`, `Room.FindInteractable`; tests: `LeverTests.cs`, `InteractableTests.cs` | Lever opens the Storage–Workshop passage; repeating does nothing. |
| AGB-FR-018 | Implemented | `Room.Goblins`, `Room.PlaceGoblin`; tests: `GoblinTests.cs` | |
| AGB-FR-019 | Implemented | `Goblin.cs` (guards one exit); Grue in `Program.Main` | Different creature behaviors. |
| AGB-FR-020 | Implemented | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`, `PlayerHealth.cs`, `Weapon.cs`, `Room.RemoveGoblin`; tests: `GoblinTests.cs`, `ItemUseTests.cs`, `GrueCommandTests.cs` | Healthy → Wounded; Wounded → Defeated; defeated Goblin is removed. |
| AGB-FR-021 | Implemented | `TreasureChest.cs`, `Room.PlaceChest`, `Program.cs` (Inner Hall); tests: `TreasureChestTests.cs` | |
| AGB-FR-022 | Implemented | `TreasureChest.TryOpen` releases Treasure into `Room.Items`; `TakeCommand.cs`; tests: `TreasureChestTests.cs`, `GrueCommandTests.cs` | Treasure cannot be taken until the chest is opened. |
| AGB-FR-023 | Implemented | `Program.Main` (`player.Carries(treasure)` → Victory); tests: `GrueCommandTests.cs` | Victory is derived from carrying the designated Treasure object. |
| AGB-FR-024 | Implemented | `Player.Defeat`, `Player.IsDefeated`, defeat check in `Program.Main`; tests: `GrueCommandTests.cs`, `GoblinTests.cs` | Grue and Goblin both end the game. |
| AGB-FR-025 | Implemented | QUIT branch in `Program.Main`; tests: `GrueCommandTests.cs`, `InputTests.cs` | QUIT is safe, also in darkness. |
| AGB-RULE-001 | Implemented | `Room.Items`, `Player.Inventory`, `TreasureChest.ContainedTreasure`; tests: `TreasureChestTests.cs` | One valid location per object. |
| AGB-RULE-002 | Implemented | `Player.TryTake`, `Player.TryDrop`; tests: `TakeTests.cs` | |
| AGB-RULE-003 | Implemented | State kept in `Door`, `Lever` (derived from room links), `Player`, `Room`; tests: `DoorTests.cs`, `LeverTests.cs`, `GoblinTests.cs` | |
| AGB-RULE-004 | Implemented | `Item.TryUse` default, `IOpenable`/`IInteractable` lookups, "cannot use/open/interact" messages; tests: `ItemUseTests.cs` | |
| AGB-RULE-005 | Implemented | `Door` vs `TreasureChest` via `IOpenable`; `Lamp`/`Potion`/`Weapon` via `Item.TryUse`; tests: `TreasureChestTests.cs`, `ItemUseTests.cs` | |
| AGB-NFR-001 | Implemented | Console text interface in `Program.cs` | |
| AGB-NFR-002 | Implemented | Messages returned by `Player`, `Door`, `TreasureChest`, `Goblin` and printed by the commands | |
| AGB-NFR-003 | Implemented | `HasValidArguments` in each command; `Program.FindCommand` for unknown verbs; tests: `InputTests.cs`, `CommandDispatchTests.cs`, `GrueCommandTests.cs` | |
| AGB-NFR-004 | Implemented | Winning route and the separate Grue, Goblin and QUIT runs listed in `README.MD` | Repeatable play paths. |
| AGB-NFR-005 | Implemented | `AdventureGame.slnx`, `.gitignore`, `README.MD` (clone/restore/build/test/run) | |
| AGB-NFR-006 | Implemented | `ICommand.DescribeInterruptedAttempt` in each command, printed before the Grue defeat in `Program.Main`; tests: `GrueCommandTests.cs` | Each command has its own narration. |
