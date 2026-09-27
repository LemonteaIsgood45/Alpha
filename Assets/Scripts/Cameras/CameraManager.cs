using UnityEngine;
using System.Collections.Generic;

using Unity.Cinemachine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private List<CinemachineCamera> _activeCinemachineCameras;

    private CinemachineCamera _currentCamera;

    private void Awake()
    {

        for (int i = 0; i < _activeCinemachineCameras.Count; i++)
        {
            if (_activeCinemachineCameras[i].enabled)
            {
                _currentCamera = _activeCinemachineCameras[i];
            }
        }
    }
}
