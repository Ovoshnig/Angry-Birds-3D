using Ovoshnig.Cursor.State;
using Ovoshnig.Window.Window;

namespace AngryBirds3D.Composition;

public class CursorStateModelWindowTrackerMediator(CursorStateModel cursorStateModel,
    WindowTracker windowTracker) : Mediator
{
    private readonly CursorStateModel _cursorStateModel = cursorStateModel;
    private readonly WindowTracker _windowTracker = windowTracker;

    protected override void Bind(CompositeDisposable disposables)
    {
        _windowTracker.IsOpen
            .Subscribe(_cursorStateModel, static (isOpen, cursorStateModel) =>
            {
                if (isOpen)
                    cursorStateModel.SetState(CursorState.UIHover);
                else
                    cursorStateModel.SetState(CursorState.GameplayHover);
            })
            .AddTo(disposables);
    }
}
