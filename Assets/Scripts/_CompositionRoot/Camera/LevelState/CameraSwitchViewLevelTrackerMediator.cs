using AngryBirds3D.Camera.Switching;
using AngryBirds3D.LevelState.Tracking;
using Cysharp.Threading.Tasks;

namespace AngryBirds3D.Composition;

public class CameraSwitchViewLevelTrackerMediator(CameraSwitchView cameraSwitchView,
    LevelStateTracker levelStateTracker) : Mediator
{
    private readonly CameraSwitchView _cameraSwitchView = cameraSwitchView;
    private readonly LevelStateTracker _levelStateTracker = levelStateTracker;

    protected override void Bind(CompositeDisposable disposables)
    {
        _levelStateTracker.MovedToNext
            .Subscribe(_cameraSwitchView, static (_, cameraSwitchView) => cameraSwitchView
                .SwitchToGeneralAsync().Forget())
            .AddTo(disposables);

        _levelStateTracker.Completed
            .Subscribe(_cameraSwitchView, static (_, cameraSwitchView) =>
            {
                cameraSwitchView.SwitchToSlingshotAsync().Forget();
                cameraSwitchView.StopSwitching();
            })
            .AddTo(disposables);
    }
}
