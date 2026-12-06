using AngryBirds3D.LevelState.Tracking;
using Ovoshnig.Cursor.State;
using System.Collections.Generic;

namespace AngryBirds3D.Composition;

public class CursorStateModelCompletionPanelViewsMediator(CursorStateModel cursorStateModel,
    IReadOnlyList<CompletionPanelView> completionPanelViews) : Mediator
{
    private readonly CursorStateModel _cursorStateModel = cursorStateModel;
    private readonly IReadOnlyList<CompletionPanelView> _completionPanelViews = completionPanelViews;

    protected override void Bind(CompositeDisposable disposables)
    {
        foreach (var panelView in _completionPanelViews)
        {
            panelView.Shown
                .Subscribe(_cursorStateModel, static (_, cursorStateModel) => cursorStateModel.SetState(
                    CursorState.UIHover))
                .AddTo(disposables);
        }
    }
}
