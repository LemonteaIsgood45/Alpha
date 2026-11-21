using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;


    //---------------TunnelManagementSegment-------------------
    [SerializeField] public float tunnelSpeed = 50f;
    //Remember the ObjectPool foo
    [SerializeField] public int totalTunnelSectionLoaded = 10; 

    public bool isHandGestureMode = false;
    public bool IsSettingUIOn;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        //refactor this
        Time.timeScale = 1f;
        Debug.Log("6");
        DontDestroyOnLoad(gameObject);
    }
}
