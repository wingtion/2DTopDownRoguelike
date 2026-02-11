# ⚔️ 2D Top-Down Survivor Roguelike

A Unity-based action survivor game where the player fights endless waves of enemies, collects loot, and defeats powerful bosses.

##  Key Features
*   **Wave System:** Endless waves with increasing difficulty and dynamic enemy composition (Slow, Fast, Tank, Ranged).
*   **Boss Battles:** A pattern-based Boss spawns every 3 waves, featuring burst and spread projectile attacks.
*   **Player Abilities:**
    *   **Shuriken (E):** Throws 5 spinning projectiles in a fan pattern that return to the player.
    *   **Dash (F):** A quick burst of speed that grants temporary invincibility (with ghost trail effect).
*   **Upgrade System:** Level up to choose from random stat upgrades (Speed, Damage, Size, Attack Cooldown).
*   **Loot & Economy:**
    *   Collect XP Gems to level up.
    *   Collect Coins to open Chests.
    *   **Magnet Powerup:** Pulls all XP/Coins on the map to the player.
*   **Interactive Chests:** Spend coins to heal or get stat boosts.
*   **Visual Polish:** Floating damage numbers, hit flashes, and particle effects.

## 📂 Project Structure
*   `Scripts/Managers`: Handles Game Loop, UI, and Spawning logic.
*   `Scripts/Player`: Player movement, health, and ability logic.
*   `Scripts/Enemies`: Enemy AI, Boss Controller, and behaviors.
*   `Scripts/UI`: Damage Popups, HUD, and Warning systems.
