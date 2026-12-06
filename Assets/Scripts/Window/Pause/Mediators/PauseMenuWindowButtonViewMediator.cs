using Ovoshnig.Window.Window;

namespace Ovoshnig.Window.Pause;

public class PauseMenuWindowButtonViewMediator(PauseMenuWindow pauseMenuWindow, PauseButtonView view)
    : UIViewMediator<PauseButtonView>(view)
{
    private readonly PauseMenuWindow _pauseMenuWindow = pauseMenuWindow;

    protected override void OnViewEnabled(PauseButtonView view, CompositeDisposable viewDisposables)
    {
        _pauseMenuWindow.IsOpen
            .Subscribe(view, static (isOpen, view) => view.SetInteractable(!isOpen))
            .AddTo(viewDisposables);

        view.Clicked
            .Subscribe(_pauseMenuWindow, static (_, pauseMenuWindow) => pauseMenuWindow.TryOpen())
            .AddTo(viewDisposables);
    }
}
