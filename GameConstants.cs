using Microsoft.Maui.Graphics;

namespace TetrisIOS;

static class GameConstants
{
    public const int BoardCols = 10;
    public const int BoardRows = 20;
    public const int LockDelayMs = 500;
    public const int SoftDropScore = 1;
    public const int HardDropScore = 2;
    public const int LinesPerLevel = 10;

    public static readonly int[] ScoreTable = [0, 100, 300, 500, 800];

    public static readonly int[] LevelSpeeds =
    [
        800, 717, 633, 550, 467, 383, 300, 217, 133, 100,
        83,  83,  83,  67,  67,  67,  50,  50,  50,  50,
    ];

    public static readonly Color[] PieceColors =
    [
        Color.FromRgb(0,   240, 240), // I – cyan
        Color.FromRgb(240, 240,   0), // O – yellow
        Color.FromRgb(160,   0, 240), // T – purple
        Color.FromRgb(0,   240,   0), // S – green
        Color.FromRgb(240,   0,   0), // Z – red
        Color.FromRgb(0,     0, 240), // J – blue
        Color.FromRgb(240, 160,   0), // L – orange
    ];
}
