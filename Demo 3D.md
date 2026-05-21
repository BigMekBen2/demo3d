# Demo 3D

Purpose: see what level of 3D sophistication claude can generate with raylib-cs and minimal instructions.
I am deliberately keeping the scope and graphic fidelity requirements low for this.

Game environment:
A flat ground plane, approximately sized for the player to take about 30 seconds of walking to reach the edge from the center.  Ground plane shaded in a black and white checker pattern; the white and black should be desaturated by 20%.
A set of four boundary walls at the extens of the ground plane, checkered orange and blue, desaturated by 20%.  Collision detection to keep the player from penetrating the walls and leaving the environment.
Randomly placed cubes and spheres scattered across ground plane, resting on but not penetrating the floor.  No gravity or collision detection.


Gameplay Features:
View is from the eye of the player avatar, like in a first person shooter.
Player uses keyboard WASD to move in the XZ plane, like in an FPS.
Player uses keyboard up, down, left, right for mouselook, like in an FPS.
