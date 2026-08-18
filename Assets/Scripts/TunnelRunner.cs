using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TunnelRunner : MonoBehaviour
{
    private List<GameObject> tunnels = new();
    private List<GameObject> activeObstacles = new();
    public ObjectPool configurableObstacles;

    float speed;

    //z - axis
    float recycleThreshold = -100f;
    float tunnelLength = 99;

    GameObject LastTunnel;

    private void Awake()
    {
        for (int i = 0; i < GameManager.instance.totalTunnelSectionLoaded; i++)
        {
            GameObject tunnel = GameManager.instance.tunnelPool.GetObject();
            tunnel.transform.position = transform.position + new Vector3(0, 0, tunnelLength) * i;
            tunnel.transform.localScale = transform.localScale;
            tunnel.SetActive(true);
            tunnels.Add(tunnel);
        }
        LastTunnel = tunnels[tunnels.Count - 1];
        speed = GameManager.instance.tunnelSpeed;
    }

    private void Start()
    {
        StartCoroutine(StartSpawningObstacles());
    }

    private void Update()
    {
        float moveDistance = speed * Time.deltaTime;

        for (int i = 0; i < tunnels.Count; i++)
        {
            tunnels[i].transform.Translate(Vector3.back * moveDistance, Space.World);

            if (tunnels[i].transform.position.z <= recycleThreshold)
            {
                RecycleTunnel(tunnels[i]);
            }
        }

        for (int i = activeObstacles.Count - 1; i >= 0; i--)
        {
            activeObstacles[i].transform.Translate(Vector3.back * moveDistance, Space.World);
            if (activeObstacles[i].transform.position.z <= recycleThreshold)
            {
                RecycleObstacle(activeObstacles[i], i);
            }
        }
    }

    private IEnumerator StartSpawningObstacles()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            SpawnObstacles();
            yield return new WaitForSeconds(1f);
        }
    }

    void SpawnObstacles()
    {
        int difficulty = UnityEngine.Random.Range(1, 4);
        float maxSpawn = (GameManager.instance.totalTunnelSectionLoaded - 1) * tunnelLength;

        GameObject obstacle = configurableObstacles.GetObject();
        obstacle.transform.position = new Vector3(0, 0, maxSpawn);
        obstacle.TryGetComponent<ConfigurableObstacle>(out ConfigurableObstacle script);
        script.Initialize(difficulty);
        obstacle.SetActive(true);
        activeObstacles.Add(obstacle);
    }

    void RecycleTunnel(GameObject tunnel)
    {
        float highestZ = LastTunnel.transform.position.z;
        tunnel.transform.position = new Vector3(0, 0, highestZ + tunnelLength);
        LastTunnel = tunnel;
    }

    private void RecycleObstacle(GameObject obstacle, int index)
    {
        obstacle.TryGetComponent<ConfigurableObstacle>(out ConfigurableObstacle script);
        script.Destroy();
        obstacle.SetActive(false);
        activeObstacles.RemoveAt(index);
    }
}
