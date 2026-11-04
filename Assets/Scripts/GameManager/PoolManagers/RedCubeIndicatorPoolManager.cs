using System.Collections.Generic;
using UnityEngine;

public class RedCubeIndicatorPoolManager : MonoBehaviour
{
    [SerializeField] private List<GameObjectVector3EventChannelSO> _redCubeIndicatorEventChannels;
    [SerializeField] private List<GameObjectEventChannelSO> _onReturnToPool;
    [SerializeField] private ObjectPool _redCubeIndicatorPool;

    private Dictionary<GameObject, GameObject> _indicatorMap = new();

    private void OnEnable()
    {
        for (int i = 0; i < _redCubeIndicatorEventChannels.Count; i++)
        {
            if (_redCubeIndicatorEventChannels[i] != null)
            {
                _redCubeIndicatorEventChannels[i].OnEventRaised += OnRedCubeIndicatorSpawn;
            }
        }

        for (int i = 0; i < _onReturnToPool.Count; i++)
        {
            if (_onReturnToPool[i] != null)
            {
                _onReturnToPool[i].OnEventRaised += OnReturnGameObjectToPool;
            }
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < _redCubeIndicatorEventChannels.Count; i++)
        {
            if (_redCubeIndicatorEventChannels[i] != null)
            {
                _redCubeIndicatorEventChannels[i].OnEventRaised -= OnRedCubeIndicatorSpawn;
            }
        }

        for (int i = 0; i < _onReturnToPool.Count; i++)
        {
            if (_onReturnToPool[i] != null)
            {
                _onReturnToPool[i].OnEventRaised -= OnReturnGameObjectToPool;
            }
        }
    }

    private void OnRedCubeIndicatorSpawn(Vector3 position, GameObject gameObject)
    {
        var indicator = _redCubeIndicatorPool.GetObject();
        indicator.transform.position = position;
        indicator.SetActive(true);
        _indicatorMap[gameObject] = indicator;
    }

    private void OnReturnGameObjectToPool(GameObject projectile)
    {
        if (_indicatorMap.TryGetValue(projectile, out GameObject indicator))
        {
            _redCubeIndicatorPool.ReturnObject(indicator);
            indicator.SetActive(false);

            _indicatorMap.Remove(projectile);
        }
    }
}
