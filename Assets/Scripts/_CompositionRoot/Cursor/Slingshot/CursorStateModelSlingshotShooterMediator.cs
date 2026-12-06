using AngryBirds3D.Slingshot.Shooting;
using Ovoshnig.Cursor.State;

namespace AngryBirds3D.Composition;

public class CursorStateModelSlingshotShooterMediator(CursorStateModel cursorStateModel,
    SlingshotShooter slingshotShooter) : Mediator
{
    private readonly CursorStateModel _cursorStateModel = cursorStateModel;
    private readonly SlingshotShooter _slingshotShooter = slingshotShooter;

    protected override void Bind(CompositeDisposable disposables)
    {
        _slingshotShooter.CurrentState
            .Subscribe(_cursorStateModel, static (state, cursorStateModel) =>
            {
                if (state == SlingshotState.Dragging)
                    cursorStateModel.SetState(CursorState.GameplayGrab);
                else if (state == SlingshotState.Idle)
                    cursorStateModel.SetState(CursorState.GameplayHover);
            })
            .AddTo(disposables);
    }
}
