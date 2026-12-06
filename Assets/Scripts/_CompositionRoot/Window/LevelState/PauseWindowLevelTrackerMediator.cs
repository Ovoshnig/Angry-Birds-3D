using AngryBirds3D.LevelState.Tracking;
using Ovoshnig.Window.Window;

namespace AngryBirds3D.Composition;

public class PauseWindowLevelTrackerMediator(PauseMenuWindow pauseMenuWindow,
    LevelStateTracker levelStateTracker) : Mediator
{
    private readonly PauseMenuWindow _pauseMenuWindow = pauseMenuWindow;
    private readonly LevelStateTracker _levelStateTracker = levelStateTracker;

    protected override void Bind(CompositeDisposable disposables)
    {
        _levelStateTracker.Completed
            .Subscribe(_pauseMenuWindow, static (_, pauseMenuWindow) => pauseMenuWindow.StopToggling())
            .AddTo(disposables);
    }
}
