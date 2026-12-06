using UnityEngine;

namespace Ovoshnig.Window.Window;

public class WindowView : MonoBehaviour
{
    private ReactiveProperty<bool> _isActive = null;

    public ReadOnlyReactiveProperty<bool> IsActive
    {
        get
        {
            if (_isActive == null)
            {
                _isActive = new ReactiveProperty<bool>();

                Observable
                    .EveryValueChanged(gameObject, static g => g != null && g.activeSelf)
                    .Subscribe(_isActive, static (activeSelf, isActive) => isActive.Value = activeSelf)
                    .RegisterTo(destroyCancellationToken);
            }

            return _isActive;
        }
    }

    private void OnDestroy() => _isActive.Dispose();

    public void SetActive(bool isActive) => gameObject.SetActive(isActive);
}
