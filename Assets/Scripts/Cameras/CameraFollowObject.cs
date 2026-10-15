using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFollowObject : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float distance = 10f;

    private Player player;

    private void Awake()
    {
        player = playerTransform.gameObject.GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = playerTransform.position + playerTransform.forward * distance;
    }
}
