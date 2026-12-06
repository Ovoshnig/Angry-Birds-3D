using Ovoshnig.Scene.Switching;

namespace AngryBirds3D.Composition;

public class InputActionsSceneSwitchMediator(InputActions inputActions, SceneSwitch sceneSwitch) : Mediator
{
    private readonly InputActions _inputActions = inputActions;
    private readonly SceneSwitch _sceneSwitch = sceneSwitch;

    protected override void Bind(CompositeDisposable disposables)
    {
        _sceneSwitch.IsSceneLoading
            .Subscribe(_inputActions, static (isLoading, inputActions) =>
            {
                if (isLoading)
                    inputActions.Disable();
                else
                    inputActions.Enable();
            })
            .AddTo(disposables);
    }
}
