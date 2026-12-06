using AngryBirds3D.LevelState.Tracking;
using AngryBirds3D.Slingshot.Shooting;
using Cysharp.Threading.Tasks;

namespace AngryBirds3D.Composition;

public class SlingshotShooterLevelTrackerMediator(SlingshotShooter slingshotShooter,
    LevelStateTracker levelStateTracker) : Mediator
{
    private readonly SlingshotShooter _slingshotShooter = slingshotShooter;
    private readonly LevelStateTracker _levelStateTracker = levelStateTracker;

    protected override void Bind(CompositeDisposable disposables)
    {
        _levelStateTracker.Completed
            .Subscribe(_slingshotShooter, static (_, slingshotShooter) => slingshotShooter.StopShooting())
            .AddTo(disposables);
    }
}
