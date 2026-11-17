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
        if (_isEnable)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private void OnSetting()
    {
        if (_isEnable)
        {
            FadeOutAndDisable();
        }
        else
        {
            FadeInAndEnable();
        }

        _isEnable = !_isEnable;
        UpdateManager();
    }

    public void Close()
    {
        if (_isEnable)
        {
            FadeOutAndDisable();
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
