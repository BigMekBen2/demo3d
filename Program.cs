using System;
using System.Numerics;
using Raylib_cs;

const int SCREEN_W = 1280;
const int SCREEN_H = 720;
const float HALF_WORLD = 150f;
const float PLAYER_RADIUS = 0.3f;
const float MOVE_SPEED = 5f;
const float LOOK_TAP_DEG = 9f;
const float LOOK_HOLD_DEG_PER_SEC = 60f;
const float TILE = 10f;

// Desaturated colors
static Color Desat(byte r, byte g, byte b)
{
    byte gray = (byte)((r + g + b) / 3);
    return new Color(
        (byte)(r * 0.8f + gray * 0.2f),
        (byte)(g * 0.8f + gray * 0.2f),
        (byte)(b * 0.8f + gray * 0.2f),
        (byte)255);
}

Color FLOOR_WHITE  = Desat(255, 255, 255);
Color FLOOR_BLACK  = Desat(0, 0, 0);
Color WALL_ORANGE  = Desat(255, 127, 0);
Color WALL_BLUE    = Desat(0, 0, 255);

// Random objects
var rng = new Random(42);
var objects = new SceneObj[20];
Color[] palette = [
    Color.Red, Color.Green, Color.Yellow, Color.Magenta, Color.Lime,
    Color.Gold, Color.SkyBlue, Color.Violet, Color.Orange, Color.Pink
];
for (int i = 0; i < objects.Length; i++)
{
    float size = 3f + (float)rng.NextDouble() * 5f;
    float x = (float)(rng.NextDouble() * 2 - 1) * 120f;
    float z = (float)(rng.NextDouble() * 2 - 1) * 120f;
    objects[i] = new SceneObj(
        new Vector3(x, size / 2f, z),
        size,
        i % 2 == 0,
        palette[rng.Next(palette.Length)]);
}

// Camera
var camera = new Camera3D
{
    Position = new Vector3(0, 1.7f, 0),
    Target   = new Vector3(0, 1.7f, 1),
    Up       = Vector3.UnitY,
    FovY     = 75f,
    Projection = CameraProjection.Perspective
};
float yaw = 0f, pitch = 0f;

// Key hold tracking
int[] heldFrames = new int[4]; // L R U D

Raylib.InitWindow(SCREEN_W, SCREEN_H, "Demo 3D");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    float dt = Raylib.GetFrameTime();

    // --- Movement ---
    var forward = new Vector3(MathF.Sin(yaw), 0, MathF.Cos(yaw));
    var right   = new Vector3(MathF.Cos(yaw), 0, -MathF.Sin(yaw));
    var newPos  = camera.Position;

    if (Raylib.IsKeyDown(KeyboardKey.W)) newPos += forward * MOVE_SPEED * dt;
    if (Raylib.IsKeyDown(KeyboardKey.S)) newPos -= forward * MOVE_SPEED * dt;
    if (Raylib.IsKeyDown(KeyboardKey.A)) newPos += right   * MOVE_SPEED * dt;
    if (Raylib.IsKeyDown(KeyboardKey.D)) newPos -= right   * MOVE_SPEED * dt;

    float limit = HALF_WORLD - PLAYER_RADIUS;
    newPos.X = Math.Clamp(newPos.X, -limit, limit);
    newPos.Z = Math.Clamp(newPos.Z, -limit, limit);
    camera.Position = newPos;

    // --- Look ---
    KeyboardKey[] lookKeys = [KeyboardKey.Left, KeyboardKey.Right, KeyboardKey.Up, KeyboardKey.Down];
    float[] lookDelta = [0, 0, 0, 0];

    for (int k = 0; k < 4; k++)
    {
        if (Raylib.IsKeyDown(lookKeys[k]))
        {
            if (heldFrames[k] == 0)
                lookDelta[k] = LOOK_TAP_DEG * MathF.PI / 180f;
            else
                lookDelta[k] = LOOK_HOLD_DEG_PER_SEC * dt * MathF.PI / 180f;
            heldFrames[k]++;
        }
        else
        {
            heldFrames[k] = 0;
        }
    }

    yaw   += lookDelta[0];
    yaw   -= lookDelta[1];
    pitch += lookDelta[2];
    pitch -= lookDelta[3];
    pitch = Math.Clamp(pitch, -89f * MathF.PI / 180f, 89f * MathF.PI / 180f);

    camera.Target = camera.Position + new Vector3(
        MathF.Sin(yaw) * MathF.Cos(pitch),
        MathF.Sin(pitch),
        MathF.Cos(yaw) * MathF.Cos(pitch));

    // --- Draw ---
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Raylib.BeginMode3D(camera);

    // Ground (30x30 tiles)
    int tiles = (int)(HALF_WORLD / TILE);
    for (int xi = -tiles; xi < tiles; xi++)
    for (int zi = -tiles; zi < tiles; zi++)
    {
        Color c = ((xi + zi) & 1) == 0 ? FLOOR_WHITE : FLOOR_BLACK;
        Raylib.DrawCube(
            new Vector3((xi + 0.5f) * TILE, -0.5f, (zi + 0.5f) * TILE),
            TILE, 1f, TILE, c);
    }

    // Walls — 4 sides, 2 checker rows tall (10 units each)
    int wallTiles = tiles * 2; // 30 tiles along length
    int wallRows  = 2;         // 20 units tall
    for (int col = 0; col < wallTiles; col++)
    for (int row = 0; row < wallRows; row++)
    {
        Color wc(int c, int r) => ((c + r) & 1) == 0 ? WALL_ORANGE : WALL_BLUE;
        float tx = (col - tiles + 0.5f) * TILE;
        float ty = row * TILE + TILE / 2f;

        // North (Z = +150)
        Raylib.DrawCube(new Vector3(tx, ty, HALF_WORLD), TILE, TILE, 1f, wc(col, row));
        // South (Z = -150)
        Raylib.DrawCube(new Vector3(tx, ty, -HALF_WORLD), TILE, TILE, 1f, wc(col, row));
        // East (X = +150)
        Raylib.DrawCube(new Vector3(HALF_WORLD, ty, tx), 1f, TILE, TILE, wc(col, row));
        // West (X = -150)
        Raylib.DrawCube(new Vector3(-HALF_WORLD, ty, tx), 1f, TILE, TILE, wc(col, row));
    }

    // Objects
    foreach (var obj in objects)
    {
        if (obj.IsCube)
            Raylib.DrawCube(obj.Pos, obj.Size, obj.Size, obj.Size, obj.Col);
        else
            Raylib.DrawSphere(obj.Pos, obj.Size / 2f, obj.Col);
    }

    Raylib.EndMode3D();
    Raylib.DrawFPS(10, 10);
    Raylib.EndDrawing();
}

Raylib.CloseWindow();

record struct SceneObj(Vector3 Pos, float Size, bool IsCube, Color Col);
