Nova Thruster Interference — Space Engineers Mod Skeleton

Overview
- Minimal, working skeleton for a Space Engineers C# mod.
- Loads a session component that posts a small chat message on start.

Structure
- `modinfo.sbc`: Local mod metadata for the game launcher.
- `Data/Scripts/NovaThrusterInterference/Session.cs`: Session component entry point.

Usage
- Place this folder under `.../SpaceEngineers/Mods/` (already done).
- In-game, edit your world and add this mod from Local mods.
- Start the world; you should see a chat message: `NovaThrusterInterference: Loaded`.

Next Steps
- Implement actual logic inside `UpdateAfterSimulation()` or add entity/game logic components.
- Add a thumbnail image `thumb.png` at the mod root (optional) for easier identification in the menu.
- If you need definitions (blocks, components), create `.sbc` files under the `Data/` folder as needed.

