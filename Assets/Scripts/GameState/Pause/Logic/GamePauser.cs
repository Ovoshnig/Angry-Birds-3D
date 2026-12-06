namespace Ovoshnig.GameState.Pause;

public sealed class GamePauser : IDisposable
{
    private readonly ReactiveProperty<bool> _isPaused = new(false);

    public ReadOnlyReactiveProperty<bool> IsPaused => _isPaused;

    public void Dispose() => _isPaused.Dispose();

    public void TogglePause() => SetPause(!_isPaused.Value);

    public void SetPause(bool isPaused)
    {
        _isPaused.Value = isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }
}
