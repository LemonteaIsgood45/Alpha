using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class GestureReceiver : MonoBehaviour
{
    [Serializable]
    class Packet
    {
        public int move_x;
        public int move_y;
        public bool shooting;
        public bool open_settings;
        public float aim_x;
        public float aim_y;
    }

    public static GestureReceiver Instance { get; private set; }

    public int Port = 5052;
    public float TimeoutSeconds = 0.5f;
    public int MoveX { get; private set; }
    public int MoveY { get; private set; }
    public bool Shooting { get; private set; }
    public float AimX { get; private set; }
    public float AimY { get; private set; }
    public bool Connected { get; private set; }
    public void ResetConnection() { Connected = false; }
    public bool OpenSettings { get; private set; }

    UdpClient client;
    Thread thread;
    volatile bool running;
    readonly object lockObj = new object();
    Packet latest;
    float lastReceive;

    void Awake()
    {
        if (Instance != null && Instance != this) return;
        Instance = this;
        Application.runInBackground = true;
    }

    void Start()
    {
        Debug.Log($"GestureReceiver Start on '{name}' (root: '{transform.root.name}'), isInstance={Instance == this}", this);
        client = new UdpClient(Port);
        running = true;
        thread = new Thread(Listen) { IsBackground = true };
        thread.Start();
    }

    void Listen()
    {
        var ep = new IPEndPoint(IPAddress.Any, 0);
        while (running)
        {
            try
            {
                byte[] data = client.Receive(ref ep);
                var p = JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(data));
                lock (lockObj) { latest = p; }
            }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
        }
    }

    void Update()
    {
        Packet p;
        lock (lockObj) { p = latest; latest = null; }

        if (p != null)
        {
            MoveX = p.move_x;
            MoveY = p.move_y;
            Shooting = p.shooting;
            OpenSettings = p.open_settings;
            AimX = p.aim_x;
            AimY = p.aim_y;
            lastReceive = Time.time;
            Connected = true;
        }
        else if (Time.time - lastReceive > TimeoutSeconds)
        {
            MoveX = MoveY = 0;
            Shooting = false;
            OpenSettings = false;
        }
    }

    void OnDestroy()
    {
        running = false;
        client?.Close();
        thread?.Join(200);
    }
}