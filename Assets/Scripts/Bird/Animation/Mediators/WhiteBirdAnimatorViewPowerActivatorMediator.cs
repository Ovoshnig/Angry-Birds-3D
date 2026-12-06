using AngryBirds3D.Bird.Power;
using Ovoshnig.Mediation;

namespace AngryBirds3D.Bird.Animation;

public class WhiteBirdAnimatorViewPowerActivatorMediator(BirdPowerActivator birdPowerActivator) : Mediator
{
    private readonly BirdPowerActivator _birdPowerActivator = birdPowerActivator;

    protected override void Bind(CompositeDisposable disposables)
    {
        _birdPowerActivator.Activated
            .Where(static entityView => entityView.PowerView.PowerType == BirdPowerType.EggDropping)
            .Subscribe(static entityView => entityView.AnimatorView.SetTrigger(
                BirdAnimationConstants.EggDroppedTriggerId))
            .AddTo(disposables);
    }
}
