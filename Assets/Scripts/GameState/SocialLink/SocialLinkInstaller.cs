using Ovoshnig.Extensions.VContainer;

namespace Ovoshnig.GameState.SocialLink;

[Serializable]
public class SocialLinkInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstancesInHierarchy<SocialLinkButtonView>();
        builder.RegisterEntryPoint<SocialLinkOpenerButtonViewsMediator>();
    }
}
