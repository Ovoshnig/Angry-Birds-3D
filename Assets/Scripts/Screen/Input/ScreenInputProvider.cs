using Ovoshnig.InputProvision.Provision;

namespace Ovoshnig.Screen.Input;

public class ScreenInputProvider : InputProvider<InputActions.ScreenActions>
{
    public ScreenInputProvider(InputActions inputActions) : base(inputActions.Screen)
    {
        ToggleFullScreenPressed = ObserveButton(static a => a.ToggleFullScreen);
        SkipSplashImagePressed = ObserveButton(static a => a.SkipSplashImage);
    }

    public ReadOnlyReactiveProperty<bool> ToggleFullScreenPressed { get; }
    public ReadOnlyReactiveProperty<bool> SkipSplashImagePressed { get; }

    protected override void EnableActions() => Actions.Enable();

    protected override void DisableActions() => Actions.Disable();
}
