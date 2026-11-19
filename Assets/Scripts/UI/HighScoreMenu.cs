using TMPro;
using UnityEngine;

public class HighScoreMenu : MonoBehaviour
{
    [SerializeField] private GameObject _listMember;
    [SerializeField] private GameObject _content;

    private HighScoreManager _hs;

    private void Awake()
    {
        _hs = Object.FindAnyObjectByType<HighScoreManager>();
    }

    private void Start()
    {
        if (_hs != null)
        {
            for (int i = 0; i < _hs.Entries.Count; i++)
            {
                var member = Object.Instantiate(_listMember, _content.transform);
                member.SetActive(true);

                var texts = member.GetComponentsInChildren<TMP_Text>();
                texts[0].text = (i + 1).ToString();
                texts[1].text = _hs.Entries[i].score.ToString("D10");
            }
        }
    }
}
