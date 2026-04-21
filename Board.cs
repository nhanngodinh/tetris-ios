namespace TetrisIOS;

class Board
{
    private readonly int?[,] _grid = new int?[GameConstants.BoardRows, GameConstants.BoardCols];

    public int? this[int row, int col] => _grid[row, col];

    public bool IsValid(IEnumerable<(int r, int c)> cells)
    {
        foreach (var (r, c) in cells)
        {
            if (c < 0 || c >= GameConstants.BoardCols) return false;
            if (r >= GameConstants.BoardRows) return false;
            if (r >= 0 && _grid[r, c] is not null) return false;
        }
        return true;
    }

    public void Lock((int r, int c)[] cells, int kind)
    {
        foreach (var (r, c) in cells)
            if (r >= 0 && r < GameConstants.BoardRows)
                _grid[r, c] = kind;
    }

    public int ClearLines()
    {
        int cleared = 0;
        for (int r = GameConstants.BoardRows - 1; r >= 0; r--)
        {
            if (IsRowFull(r)) { RemoveRow(r); r++; cleared++; }
        }
        return cleared;
    }

    public bool IsToppedOut()
    {
        for (int c = 0; c < GameConstants.BoardCols; c++)
            if (_grid[0, c] is not null) return true;
        return false;
    }

    private bool IsRowFull(int r)
    {
        for (int c = 0; c < GameConstants.BoardCols; c++)
            if (_grid[r, c] is null) return false;
        return true;
    }

    private void RemoveRow(int row)
    {
        for (int r = row; r > 0; r--)
            for (int c = 0; c < GameConstants.BoardCols; c++)
                _grid[r, c] = _grid[r - 1, c];
        for (int c = 0; c < GameConstants.BoardCols; c++)
            _grid[0, c] = null;
    }
}
