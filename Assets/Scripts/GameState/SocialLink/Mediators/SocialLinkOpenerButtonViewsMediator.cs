using System.Collections.Generic;

namespace Ovoshnig.GameState.SocialLink;

public class SocialLinkOpenerButtonViewsMediator(IReadOnlyList<SocialLinkButtonView> views)
    : UIViewsMediator<SocialLinkButtonView>(views)
{
    protected override void OnViewEnabled(SocialLinkButtonView view, CompositeDisposable viewDisposables)
    {
        view.Clicked
            .Subscribe(_ => Application.OpenURL(view.Url))
            .AddTo(viewDisposables);
    }
}
