using Ovoshnig.UI.Basic;
using Ovoshnig.UI.Input;
using System.Collections.Generic;

namespace Ovoshnig.UI.PanelSwitching;

public class InputProviderCloseButtonViewsMediator(UIInputProvider uIInputProvider,
    IReadOnlyList<PanelCloseButtonView> views) : UIViewsMediator<PanelCloseButtonView>(views)
{
    private readonly UIInputProvider _uiInputProvider = uIInputProvider;

    protected override void OnViewEnabled(PanelCloseButtonView view, CompositeDisposable viewDisposables)
    {
        _uiInputProvider.CancelPressed
            .Pairwise()
            .Where(static pressed => !pressed.Previous && pressed.Current)
            .Subscribe(view, static (_, view) => view.Switch())
            .AddTo(viewDisposables);
    }
}
