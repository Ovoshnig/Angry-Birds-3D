using System.Linq;

namespace Ovoshnig.Audio.Tuning;

public class AudioSliderModelsPanelMediator(IReadOnlyList<AudioSliderModel> sliderModels,
    AudioSliderPanelView view) : UIViewMediator<AudioSliderPanelView>(view)
{
    private readonly IReadOnlyList<AudioSliderModel> _sliderModels = sliderModels;

    protected override void OnViewEnabled(AudioSliderPanelView view, CompositeDisposable viewDisposables)
    {
        foreach (AudioSliderModel model in _sliderModels)
        {
            view.SetRange(model.Channel, model.MinValue, model.MaxValue);

            model.Value
                .Subscribe(value => view.SetValueWithoutNotify(model.Channel, value))
                .AddTo(viewDisposables);
        }

        view.ValueChanged
            .Subscribe(_sliderModels, static (change, sliderModels) =>
            {
                AudioSliderModel model = sliderModels.FirstOrDefault(m => m.Channel == change.Channel);
                model?.SetClampedValue(change.Value);
            })
            .AddTo(viewDisposables);
    }
}
