using AngryBirds3D.Bird.Flight;
using AngryBirds3D.Bird.Power;
using AngryBirds3D.Camera.Switching;
using Cysharp.Threading.Tasks;

namespace AngryBirds3D.Composition;

public class CameraSwitchViewBirdFlyerMediator(CameraSwitchView cameraSwitchView, BirdFlyer birdFlyer)
    : Mediator
{
    private readonly CameraSwitchView _cameraSwitchView = cameraSwitchView;
    private readonly BirdFlyer _birdFlyer = birdFlyer;

    protected override void Bind(CompositeDisposable disposables)
    {
        _birdFlyer.BirdCollided
            .Where(static birdEntityView => birdEntityView.PowerView.PowerType != BirdPowerType.EggDropping)
            .Subscribe(_cameraSwitchView, static (_, cameraSwitchView) => cameraSwitchView
                .SwitchToStructureAsync().Forget())
            .AddTo(disposables);
    }
}
