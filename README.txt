# Drone vs Enemy Combat Simulation 🎮

 Controls
- W / S - Move drone forward / backward
- A / D - Rotate drone left / right
- Q / E - Move drone up / down
- Space - Fire missile
- Left Mouse Click - Fire bullet
- Camera - Follows the drone automatically
- R - RESTART the game.


 Features Implemented:
- Player-controlled **drone movement** (6 directions: forward, backward, rotate, up, down).
- Missile system: missiles fire from the drone and damage enemies.
- Bullet system: both drone and enemies fire bullets with collision detection.
- Enemy AI:
  - Patrol between waypoints.
  - Detects drone within range.
  - Shoots at drone when detected.
- Health system:
  - Drone and enemies have health bars.
  - Health decreases when hit by bullets/missiles.
- Game Over screen when drone health reaches 0.
- Basic effects for bullets, missiles, and explosions.



 Known Bugs / Limitations:
- Bullets sometimes pass through targets if colliders aren’t aligned perfectly.
- Enemy AI rotation can look a bit stiff when switching between patrol and shooting.
- Drone physics may feel “floaty” if Rigidbody settings aren’t tuned.
- No score system yet (only survival-based gameplay).
- Currently single-player only.

