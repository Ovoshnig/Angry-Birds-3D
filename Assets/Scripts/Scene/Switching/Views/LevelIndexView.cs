using TMPro;

namespace Ovoshnig.Scene.Switching;

[RequireComponent(typeof(TMP_Text))]
public sealed class LevelIndexView : UIView
{
    private TMP_Text _text;
    private SceneSwitchButtonView _buttonView;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        _buttonView = GetComponentInParent<SceneSwitchButtonView>();
    }

    private void Start()
    {
        _buttonView.IsInteractable
            .Subscribe(_text, static (isInteractable, text) => text.enabled = isInteractable)
            .AddTo(this);
    }

#if UNITY_EDITOR
    public void SetIndex(int index)
    {
        if (UnityEditor.EditorApplication.isPlaying)
            return;

        GetComponent<TMP_Text>().SetText("{0}", index);
    }
#endif
}
