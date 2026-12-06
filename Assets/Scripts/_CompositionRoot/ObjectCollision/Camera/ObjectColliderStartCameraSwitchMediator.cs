using AngryBirds3D.Camera.Switching;
using Ovoshnig.ObjectCollision.Collision;

namespace AngryBirds3D.Composition;

public class ObjectColliderStartCameraSwitchMediator(ObjectCollider objectCollider,
    StartCameraSwitch startCameraSwitch) : Mediator
{
    private readonly ObjectCollider _objectCollider = objectCollider;
    private readonly StartCameraSwitch _startCameraSwitch = startCameraSwitch;

    protected override void Bind(CompositeDisposable disposables)
    {
        _startCameraSwitch.Completed
            .Subscribe(_objectCollider, static (_, objectCollider) => objectCollider.Subscribe())
            .AddTo(disposables);
    }
}
