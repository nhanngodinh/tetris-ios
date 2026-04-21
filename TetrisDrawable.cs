using Microsoft.Maui.Graphics;

namespace TetrisIOS;

class TetrisDrawable : IDrawable
{
    public GameEngine? Engine { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Engine == null) return;

        float cellSize = MathF.Min(
            dirtyRect.Width  / GameConstants.BoardCols,
            dirtyRect.Height / GameConstants.BoardRows);
        float boardW = cellSize * GameConstants.BoardCols;
        float boardH = cellSize * GameConstants.BoardRows;
        float ox = (dirtyRect.Width  - boardW) / 2f;
        float oy = (dirtyRect.Height - boardH) / 2f;

        // Background
        canvas.FillColor = Color.FromRgb(35, 35, 35);
        canvas.FillRectangle(ox, oy, boardW, boardH);

        // Grid lines
        canvas.StrokeColor = Color.FromRgb(55, 55, 55);
        canvas.StrokeSize = 0.5f;
        for (int c = 1; c < GameConstants.BoardCols; c++)
            canvas.DrawLine(ox + c * cellSize, oy, ox + c * cellSize, oy + boardH);
        for (int r = 1; r < GameConstants.BoardRows; r++)
            canvas.DrawLine(ox, oy + r * cellSize, ox + boardW, oy + r * cellSize);

        // Locked cells
        for (int r = 0; r < GameConstants.BoardRows; r++)
            for (int c = 0; c < GameConstants.BoardCols; c++)
            {
                var kind = Engine.Board[r, c];
                if (kind.HasValue)
                    DrawCell(canvas, ox + c * cellSize, oy + r * cellSize, cellSize,
                             GameConstants.PieceColors[kind.Value], 1f);
            }

        // Ghost piece
        foreach (var (r, c) in Engine.GhostCells())
            if (r >= 0)
                DrawCell(canvas, ox + c * cellSize, oy + r * cellSize, cellSize,
                         GameConstants.PieceColors[Engine.Current.Kind], 0.22f);

        // Active piece
        foreach (var (r, c) in Engine.Current.Cells())
            if (r >= 0)
                DrawCell(canvas, ox + c * cellSize, oy + r * cellSize, cellSize,
                         GameConstants.PieceColors[Engine.Current.Kind], 1f);

        // Game over overlay
        if (Engine.Over)
        {
            canvas.FillColor = Colors.Black.WithAlpha(0.65f);
            canvas.FillRectangle(ox, oy, boardW, boardH);

            canvas.FontSize = cellSize * 0.6f;
            canvas.FontColor = Colors.White;
            canvas.DrawString("GAME OVER",
                ox, oy + boardH / 2f - cellSize * 1.2f, boardW, cellSize * 1.4f,
                HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontSize = cellSize * 0.37f;
            canvas.FontColor = Colors.Silver;
            canvas.DrawString("tap ↺ to restart",
                ox, oy + boardH / 2f + cellSize * 0.2f, boardW, cellSize * 1.2f,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }

    private static void DrawCell(ICanvas canvas, float x, float y, float size, Color color, float alpha)
    {
        const float pad = 1f;
        float inner = size - pad * 2;

        canvas.FillColor = color.WithAlpha(alpha);
        canvas.FillRectangle(x + pad, y + pad, inner, inner);

        if (alpha > 0.5f)
        {
            // top highlight
            canvas.FillColor = Colors.White.WithAlpha(0.18f);
            canvas.FillRectangle(x + pad + 1, y + pad + 1, inner - 2, inner / 4f);

            // border
            canvas.StrokeColor = color.WithAlpha(0.45f);
            canvas.StrokeSize = 1f;
            canvas.DrawRectangle(x + pad, y + pad, inner, inner);
        }
    }
}
