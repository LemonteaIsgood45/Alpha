using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PointMultiplierColiectible : Collectible
{
    //maybe set this to be scriptable
    [SerializeField] private float multiplier;
    [SerializeField] private float duration;

    public override void OnCollect()
    {
        ScoreManager.instance.ApplyTemporaryMultiplier(multiplier, duration);
        gameObject.SetActive(false);
    }

    public override void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            OnCollect();
        }
    }
}
