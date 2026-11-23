using UnityEngine;

public class SettingContainer : MonoBehaviour
{
    [SerializeField] private VoidEventChannelSO _onSetting;
    private CanvasGroup canvasGroup;
    private bool _isEnable = false;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        if (!_isEnable)
        {
            FadeOutAndDisable();
        }
        else
        {
            FadeInAndEnable();
        }

        UpdateManager();
    }

    private void OnEnable()
    {
        if (_onSetting != null)
        {
            _onSetting.OnEventRaised += OnSetting;
        }
    }

    private void OnDisable()
    {
        if (_onSetting != null)
        {
            _onSetting.OnEventRaised -= OnSetting;
        }
    }

    private void Update()
    {
        if (!_isEnable)
        {
            if (GameManager.instance.isHandGestureMode)
            {
                var g = GestureReceiver.Instance;
                Debug.Log(g.OpenSettings);
                if (g.OpenSettings)
                {
                    FadeInAndEnable();
                    Time.timeScale = 0f;
                    _isEnable = !_isEnable;
                    UpdateManager();
                }
            }
        }
    }

    private void OnSetting()
    {
        if (_isEnable)
        {
            FadeOutAndDisable();
            Time.timeScale = 1f;
            Debug.Log("4");
        }
        else
        {
            FadeInAndEnable();
            Time.timeScale = 0f;
        }

        _isEnable = !_isEnable;
        UpdateManager();
    }

    public void Close()
    {
        if (_isEnable)
        {
            FadeOutAndDisable();
            Time.timeScale = 1f;
            Debug.Log("5");
            _isEnable = false;
        }
        UpdateManager();
    }

    private void UpdateManager()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.IsSettingUIOn = _isEnable;
        }
    }

    public void FadeOutAndDisable()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void FadeInAndEnable()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
}
