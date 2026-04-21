namespace TetrisIOS;

class GameEngine
{
    private static readonly int[] Kinds = [0, 1, 2, 3, 4, 5, 6];
    private readonly Random _rng = new();
    private readonly List<int> _bag = [];

    public Board Board { get; } = new();
    public Tetromino Current { get; private set; }
    public int? Held { get; private set; }
    public bool HoldUsed { get; private set; }
    public int Score { get; private set; }
    public int Lines { get; private set; }
    public int Level { get; private set; } = 1;
    public bool Over { get; private set; }

    private int _lockTimer;
    private bool _lockActive;
    private int _fallAcc;

    public GameEngine() => Current = Spawn();

    public int PeekNext()
    {
        if (_bag.Count == 0) Refill();
        return _bag[^1];
    }

    private void Refill()
    {
        var tmp = Kinds.ToList();
        for (int i = tmp.Count - 1; i > 0; i--)
        { int j = _rng.Next(i + 1); (tmp[i], tmp[j]) = (tmp[j], tmp[i]); }
        _bag.AddRange(tmp);
    }

    private Tetromino Spawn()
    {
        if (_bag.Count == 0) Refill();
        int k = _bag[^1]; _bag.RemoveAt(_bag.Count - 1);
        return new Tetromino(k);
    }

    public bool OnGround() => !Board.IsValid(Current.Cells(Current.Row + 1));

    public (int r, int c)[] GhostCells()
    {
        int drop = 0;
        while (Board.IsValid(Current.Cells(Current.Row + drop + 1))) drop++;
        return Current.Cells(Current.Row + drop);
    }

    public void MoveLeft()  { if (TryMove(0, -1) && OnGround()) ResetLock(); }
    public void MoveRight() { if (TryMove(0,  1) && OnGround()) ResetLock(); }
    public void RotateCw()  => TryRotate(1);
    public void RotateCcw() => TryRotate(-1);

    public void SoftDrop()
    {
        if (TryMove(1, 0)) { Score += GameConstants.SoftDropScore; ResetLock(); }
    }

    public void HardDrop()
    {
        int drop = GhostCells()[0].r - Current.Row;
        Current.Row += drop;
        Score += drop * GameConstants.HardDropScore;
        Lock();
    }

    public void Hold()
    {
        if (HoldUsed) return;
        if (Held is null) { Held = Current.Kind; Current = Spawn(); }
        else { int s = Held.Value; Held = Current.Kind; Current = new Tetromino(s); }
        HoldUsed = true;
    }

    public void Update(int dtMs)
    {
        if (Over) return;

        if (OnGround())
        {
            if (!_lockActive) { _lockActive = true; _lockTimer = 0; }
            _lockTimer += dtMs;
            if (_lockTimer >= GameConstants.LockDelayMs) Lock();
        }
        else
        {
            _lockActive = false; _lockTimer = 0;
            _fallAcc += dtMs;
            int speed = FallSpeed();
            while (_fallAcc >= speed) { _fallAcc -= speed; if (!TryMove(1, 0)) break; }
        }
    }

    private int FallSpeed()
    {
        int idx = Math.Min(Level - 1, GameConstants.LevelSpeeds.Length - 1);
        return GameConstants.LevelSpeeds[idx];
    }

    private bool TryMove(int dr, int dc)
    {
        var cells = Current.Cells(Current.Row + dr, Current.Col + dc);
        if (!Board.IsValid(cells)) return false;
        Current.Row += dr; Current.Col += dc;
        return true;
    }

    private void TryRotate(int dir)
    {
        int newRot = ((Current.Rotation + dir) % 4 + 4) % 4;
        foreach (var (kr, kc) in WallKicks.Get(Current.Kind, Current.Rotation, newRot))
        {
            var cells = Current.Cells(Current.Row + kr, Current.Col + kc, newRot);
            if (Board.IsValid(cells)) { Current.ApplyRotation(newRot, kr, kc); ResetLock(); return; }
        }
    }

    private void ResetLock() => _lockTimer = 0;

    private void Lock()
    {
        Board.Lock(Current.Cells(), Current.Kind);
        int cleared = Board.ClearLines();
        if (cleared > 0)
        {
            Score += GameConstants.ScoreTable[cleared] * Level;
            Lines += cleared;
            Level = Lines / GameConstants.LinesPerLevel + 1;
        }
        Current = Spawn();
        HoldUsed = false; _lockActive = false; _lockTimer = 0; _fallAcc = 0;
        if (Board.IsToppedOut()) Over = true;
    }
}
