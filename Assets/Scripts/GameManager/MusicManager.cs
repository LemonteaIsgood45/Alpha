using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] _musics;
    [SerializeField] private AudioSource _musicSource;

    private int _lastIndex = -1;

    private void Start()
    {
        if (_musics != null && _musics.Length > 0 && _musicSource != null)
        {
            StartCoroutine(PlayRandomMusicPlaylist());
        }
        else
        {
            Debug.LogWarning("MusicManager: Missing audio clips or AudioSource reference.");
        }
    }

    private IEnumerator PlayRandomMusicPlaylist()
    {
        while (true)
        {
            int nextIndex;
            if (_musics.Length > 1)
            {
                do
                {
                    nextIndex = Random.Range(0, _musics.Length);
                }
                while (nextIndex == _lastIndex);
            }
            else
            {
                nextIndex = 0;
            }

            _lastIndex = nextIndex;
            _musicSource.clip = _musics[_lastIndex];
            _musicSource.Play();
            yield return new WaitWhile(() => _musicSource.isPlaying);
        }
    }
}