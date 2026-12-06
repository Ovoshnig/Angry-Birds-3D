using AngryBirds3D.Bird.Entity;
using AngryBirds3D.Bird.Flight;
using Cysharp.Threading.Tasks;
using LitMotion;
using Ovoshnig.GameSettings.BirdPower;
using System.Threading;

namespace AngryBirds3D.Bird.Power;

public sealed class BoostBirdPower(BoostPowerSettings powerSettings) : IBirdPower, IDisposable
{
    private readonly BoostPowerSettings _powerSettings = powerSettings;
    private readonly CancellationTokenSource _cts = new();

    public BirdPowerType Type => BirdPowerType.Boost;

    public void Activate(BirdEntityView birdEntityView)
    {
        BirdFlyerView flyerView = birdEntityView.FlyerView;
        BoostAsync(flyerView).Forget();
    }

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }

    private async UniTask BoostAsync(BirdFlyerView birdFlyerView)
    {
        birdFlyerView.StretchAsync(birdFlyerView.destroyCancellationToken).Forget();

        Vector3 linearVelocity = birdFlyerView.Rigidbody.linearVelocity;
        Vector3 targetVelocity = _powerSettings.BoostVelocity * linearVelocity.normalized;

        await LMotion.Create(linearVelocity, targetVelocity, _powerSettings.VelocityIncreasingDuration)
            .WithEase(_powerSettings.VelocityIncreasingEase)
            .Bind(birdFlyerView, static (velocity, birdFlyerView) =>
                birdFlyerView.Rigidbody.linearVelocity = velocity)
            .ToUniTask(_cts.Token);

        await LMotion.Create(targetVelocity, targetVelocity, _powerSettings.BoostDuration)
            .Bind(birdFlyerView, static (velocity, birdFlyerView) =>
                birdFlyerView.Rigidbody.linearVelocity = velocity)
            .ToUniTask(_cts.Token);
    }
}
