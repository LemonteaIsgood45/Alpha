using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ExplosionPoolManager : MonoBehaviour
{
    [SerializeField] private List<Vector3EventChannelSO> _explosionVector3EventChannels;
    [SerializeField] private ObjectPool _explosionPool;
    [SerializeField] private AudioClip _explosionAudio;
    [SerializeField] private float _volume = 0.6f;
    private float duration = 0; 

    private void OnEnable()
    {
        GetExplosionVFXDuration();

        for (int i = 0; i < _explosionVector3EventChannels.Count; i++)
        {
            if (_explosionVector3EventChannels[i] != null)
            {
                _explosionVector3EventChannels[i].OnEventRaised += OnExplosionChannelCall;
            }
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < _explosionVector3EventChannels.Count; i++)
        {
            if (_explosionVector3EventChannels[i] != null)
            {
                _explosionVector3EventChannels[i].OnEventRaised -= OnExplosionChannelCall;
            }
        }
    }

    private void OnExplosionChannelCall(Vector3 position)
    {
        var explosion = _explosionPool.GetObject();
        explosion.transform.position = position;
        explosion.SetActive(true);
        AudioManager.instance.PlaySoundFXClip(_explosionAudio, explosion.transform, _volume);
        StartCoroutine(ReturnRoutine(duration, explosion));
    }

    private IEnumerator ReturnRoutine(float duration, GameObject gameObject)
    {
        yield return new WaitForSeconds(duration);

        if (_explosionPool != null)
        {
            _explosionPool.ReturnObject(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void GetExplosionVFXDuration()
    {
        var gameObject = _explosionPool.GetObject();

        if (gameObject.TryGetComponent<ParticleSystem>(out ParticleSystem component))
        {
            duration = component.main.duration;
        }

        _explosionPool.ReturnObject(gameObject);
    }
}
