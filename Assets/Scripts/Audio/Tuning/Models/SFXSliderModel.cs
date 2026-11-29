using Ovoshnig.DataStorage.Storage;
using Ovoshnig.GameSettings;
using AudioSettings = Ovoshnig.GameSettings.AudioSettings;

namespace Ovoshnig.Audio.Tuning;

public sealed class SFXSliderModel(SettingsStorage settingsStorage, AudioSettings audioSettings)
    : AudioSliderModel(settingsStorage, audioSettings)
{
    public override AudioChannel Channel => AudioChannel.SFX;
    public override string MixerParameterName => AudioMixerConstants.SFXVolumeParameter;

    protected override string DataKey => SettingsConstants.SFXVolumeKey;
}
