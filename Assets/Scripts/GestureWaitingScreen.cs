using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class GestureWaitingScreen : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private GestureProcessLauncher _launcher;
    [SerializeField] private GestureReceiver _receiver;

    [SerializeField] private float _timeoutSeconds = 15f;
    [SerializeField] private bool _pauseWhileWaiting = false;

    [Header("Called when startup fails (use it to turn the toggle off)")]
    public UnityEvent OnFailed;

    private Coroutine _routine;
    private float _prevTimeScale = 1f;
    private bool _holdingPause;

    void Awake()
    {
        if (_panel != null) _panel.SetActive(false);
    }

    void OnDisable()
    {
        Hide();
    }

    public void Begin()
    {
        Cancel();
        _routine = StartCoroutine(WaitRoutine());
    }

    public void Cancel()
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = null;
        Hide();
    }

    IEnumerator WaitRoutine()
    {
        Show();
        _receiver.ResetConnection();

        float start = Time.realtimeSinceStartup;
        int dots = 0;
        float nextDot = 0f;

        while (!_receiver.Connected)
        {
            float elapsed = Time.realtimeSinceStartup - start;

            if (!_launcher.IsRunning)
            {
                yield return Fail("Hand tracking stopped unexpectedly.\nIs the camera in use?");
                yield break;
            }
            if (elapsed > _timeoutSeconds)
            {
                yield return Fail("Hand tracking took too long to start.");
                yield break;
            }

            if (Time.realtimeSinceStartup >= nextDot)
            {
                dots = (dots + 1) % 4;
                _label.text = "Starting hand tracking" + new string('.', dots);
                nextDot = Time.realtimeSinceStartup + 0.4f;
            }
            yield return null;
        }

        _routine = null;
        Hide();
    }

    IEnumerator Fail(string message)
    {
        _label.text = message;
        yield return new WaitForSecondsRealtime(2.5f);
        Debug.Log("this called 1");
        _routine = null;
        Hide();
        _launcher.StopGesture();
        OnFailed?.Invoke();
    }

    void Show()
    {
        if (_panel != null) _panel.SetActive(true);

        if (_pauseWhileWaiting && !_holdingPause)
        {
            _prevTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            _holdingPause = true;
        }
    }

    void Hide()
    {
        if (_panel != null) _panel.SetActive(false);

        if (_holdingPause)
        {
            Time.timeScale = _prevTimeScale;
            _holdingPause = false;
            Debug.Log("THIS CALLED");
        }
    }
}