using System.Collections.Generic;

namespace Ovoshnig.GameState.SocialLink;

public class SocialLinkOpenerButtonViewsMediator(IReadOnlyList<SocialLinkButtonView> views)
    : UIViewsMediator<SocialLinkButtonView>(views)
{
    protected override void OnViewEnabled(SocialLinkButtonView view, CompositeDisposable viewDisposables)
    {
        view.Clicked
            .Subscribe(view, static (_, view) => Application.OpenURL(view.Url))
            .AddTo(viewDisposables);
    }
}
