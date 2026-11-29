using AngryBirds3D.LevelScore.Score;
using NUnit.Framework;
using R3;
using System.Collections.Generic;

namespace AngryBirds3D.Tests.PlayMode.LevelScore;

public class ScoreModelReactiveTests
{
    private ScoreModel _scoreModel;

    [SetUp]
    public void SetUp() => _scoreModel = new ScoreModel();

    [TearDown]
    public void TearDown() => _scoreModel.Dispose();

    [Test]
    public void Score_OnIncrease_NotifiesObservers()
    {
        List<int> emitted = [];
        using var subscription = _scoreModel.Score.Subscribe(emitted.Add);

        _scoreModel.Increase(100);
        _scoreModel.Increase(50);

        Assert.That(emitted, Does.Contain(100));
        Assert.That(emitted, Does.Contain(150));
    }

    [Test]
    public void Score_OnReset_NotifiesZero()
    {
        List<int> emitted = [];
        _scoreModel.Increase(200);

        using var subscription = _scoreModel.Score.Subscribe(emitted.Add);

        _scoreModel.Reset();

        Assert.That(emitted, Does.Contain(0));
    }

    [Test]
    public void Score_MultipleIncreases_EmitsEachIntermediateValue()
    {
        List<int> emitted = [];
        using var subscription = _scoreModel.Score.Subscribe(emitted.Add);

        _scoreModel.Increase(10);
        _scoreModel.Increase(20);
        _scoreModel.Increase(30);

        Assert.That(_scoreModel.Score.CurrentValue, Is.EqualTo(60));
        Assert.That(emitted, Does.Contain(10));
        Assert.That(emitted, Does.Contain(30));
        Assert.That(emitted, Does.Contain(60));
    }

    [Test]
    public void ScoreFormat_ProducesExpectedFiveDigitString()
    {
        int score = 150;
        string formatted = $"{score:00000}";

        Assert.That(formatted, Is.EqualTo("00150"));
    }

    [TestCase(0, "00000")]
    [TestCase(1, "00001")]
    [TestCase(99999, "99999")]
    [TestCase(100000, "100000")]
    public void ScoreFormat_VariousValues_ProducesCorrectOutput(int score, string expected) =>
        Assert.That($"{score:00000}", Is.EqualTo(expected));
}
