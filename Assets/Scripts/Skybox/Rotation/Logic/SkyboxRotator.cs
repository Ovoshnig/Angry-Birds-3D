using LitMotion;
using Ovoshnig.GameSettings;
using UnityEngine;
using VContainer.Unity;
using Random = System.Random;

namespace Ovoshnig.Skybox.Rotation;

public class SkyboxRotator : IStartable
{
    private readonly SkyboxSettings _skyboxSettings;
    private readonly Material _skybox;

    public SkyboxRotator(SkyboxSettings skyboxSettings)
    {
        _skyboxSettings = skyboxSettings;

        _skybox = new Material(RenderSettings.skybox);
        RenderSettings.skybox = _skybox;
    }

    public void Start()
    {
        float startValue = SkyboxRotationConstants.MinValue;
        float endValue = SkyboxRotationConstants.MaxValue;
        int randomDirection = Random.Shared.Next(0, 2);

        if (randomDirection == 1)
            (startValue, endValue) = (endValue, startValue);

        float randomDegree = Mathf.Lerp(SkyboxRotationConstants.MinValue, SkyboxRotationConstants.MaxValue,
            (float)Random.Shared.NextDouble());

        LMotion.Create(startValue, endValue, _skyboxSettings.LoopDuration)
            .WithLoops(-1, LoopType.Incremental)
            .Bind((Skybox: _skybox, RandomDegree: randomDegree), static (value, state) =>
            {
                float rotation = (value + state.RandomDegree) % SkyboxRotationConstants.MaxValue;
                state.Skybox.SetFloat(SkyboxRotationConstants.RotationProperty, rotation);
            });
    }
}
