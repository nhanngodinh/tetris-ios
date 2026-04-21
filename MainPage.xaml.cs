namespace TetrisIOS;

public partial class MainPage : ContentPage
{
    private GameEngine _engine = new();
    private readonly TetrisDrawable _drawable = new();
    private IDispatcherTimer? _gameTimer;
    private IDispatcherTimer? _dasTimer;
    private DateTime _lastTick = DateTime.UtcNow;

    // DAS / ARR state
    private bool _holdingLeft, _holdingRight;
    private int _dasMs, _arrMs;
    private const int DasDelay = 170;
    private const int ArrInterval = 50;

    public MainPage()
    {
        InitializeComponent();
        _drawable.Engine = _engine;
        GameView.Drawable = _drawable;

        _gameTimer = Dispatcher.CreateTimer();
        _gameTimer.Interval = TimeSpan.FromMilliseconds(16);
        _gameTimer.Tick += OnGameTick;
        _gameTimer.Start();

        _dasTimer = Dispatcher.CreateTimer();
        _dasTimer.Interval = TimeSpan.FromMilliseconds(16);
        _dasTimer.Tick += OnDasTick;
        _dasTimer.Start();
    }

    private void OnGameTick(object? sender, EventArgs e)
    {
        var now = DateTime.UtcNow;
        int dt = (int)(now - _lastTick).TotalMilliseconds;
        _lastTick = now;
        dt = Math.Clamp(dt, 1, 100);

        _engine.Update(dt);

        ScoreLabel.Text = $"Score: {_engine.Score}";
        LevelLabel.Text = $"Level: {_engine.Level}";
        LinesLabel.Text = $"Lines: {_engine.Lines}";

        GameView.Invalidate();
    }

    private void OnDasTick(object? sender, EventArgs e)
    {
        if (_engine.Over) return;
        const int dt = 16;

        if (_holdingLeft)
        {
            _dasMs += dt;
            if (_dasMs >= DasDelay)
            {
                _arrMs += dt;
                while (_arrMs >= ArrInterval) { _arrMs -= ArrInterval; _engine.MoveLeft(); }
            }
        }
        else if (_holdingRight)
        {
            _dasMs += dt;
            if (_dasMs >= DasDelay)
            {
                _arrMs += dt;
                while (_arrMs >= ArrInterval) { _arrMs -= ArrInterval; _engine.MoveRight(); }
            }
        }
    }

    private void OnLeftPressed(object? sender, EventArgs e)
    {
        if (_engine.Over) return;
        _holdingLeft = true; _holdingRight = false;
        _dasMs = 0; _arrMs = 0;
        _engine.MoveLeft();
    }

    private void OnLeftReleased(object? sender, EventArgs e)
    {
        _holdingLeft = false; _dasMs = 0; _arrMs = 0;
    }

    private void OnRightPressed(object? sender, EventArgs e)
    {
        if (_engine.Over) return;
        _holdingRight = true; _holdingLeft = false;
        _dasMs = 0; _arrMs = 0;
        _engine.MoveRight();
    }

    private void OnRightReleased(object? sender, EventArgs e)
    {
        _holdingRight = false; _dasMs = 0; _arrMs = 0;
    }

    private void OnRotateCw(object? sender, EventArgs e)   => _engine.RotateCw();
    private void OnRotateCcw(object? sender, EventArgs e)  => _engine.RotateCcw();
    private void OnSoftDrop(object? sender, EventArgs e)   => _engine.SoftDrop();
    private void OnHardDrop(object? sender, EventArgs e)   => _engine.HardDrop();
    private void OnHold(object? sender, EventArgs e)       => _engine.Hold();

    private void OnRestart(object? sender, EventArgs e)
    {
        _engine = new GameEngine();
        _drawable.Engine = _engine;
        _holdingLeft = _holdingRight = false;
        _dasMs = _arrMs = 0;
    }
}
