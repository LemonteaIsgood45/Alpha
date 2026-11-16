using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class GestureProcessLauncher : MonoBehaviour
{
    [Header("Editor / development")]
    [Tooltip("Full path to python.exe (use your venv's python if you have one)")]
    [SerializeField] private string _pythonExe = @"D:\ComputerVisionHandGesture\mp_env\Scripts\python.exe";
    [Tooltip("Full path to app.py. The folder must also contain gesture_recognizer.task")]
    [SerializeField] private string _scriptPath = @"D:\ComputerVisionHandGesture\app.py";

    [Header("Built game")]
    [Tooltip("Path of the packaged exe, relative to StreamingAssets")]
    [SerializeField] private string _builtExeRelative = "GestureApp/app.exe";

    private Process _proc;

    public bool IsRunning => _proc != null && !_proc.HasExited;

    public void StartGesture()
    {
        if (IsRunning) return;

        ProcessStartInfo psi;
#if UNITY_EDITOR
        psi = new ProcessStartInfo(_pythonExe, $"\"{_scriptPath}\"")
        {
            WorkingDirectory = Path.GetDirectoryName(_scriptPath)
        };
#else
        string exe = Path.Combine(Application.streamingAssetsPath, _builtExeRelative);
        psi = new ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe) };
#endif
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;

        try
        {
            _proc = Process.Start(psi);
            Debug.Log("Gesture process started");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Could not start gesture process: {e.Message}");
        }
    }

    public void StopGesture()
    {
        if (_proc == null) return;
        try
        {
            if (!_proc.HasExited)
            {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN

                Process.Start(new ProcessStartInfo("taskkill", $"/PID {_proc.Id} /T /F")
                { CreateNoWindow = true, UseShellExecute = false });
#else
                _proc.Kill();
#endif
            }
        }
        catch { }
        _proc = null;
        Debug.Log("Gesture process stopped");
    }

    public void SetEnabled(bool on)
    {
        if (on) StartGesture(); else StopGesture();
    }

    private void OnApplicationQuit() => StopGesture();
    private void OnDestroy() => StopGesture();
}
