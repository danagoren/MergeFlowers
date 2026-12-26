using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LeaderboardPopupToggle : MonoBehaviour
{
    [SerializeField] private GameObject _popup;
    [SerializeField] private LeaderboardAPI _leaderboardAPI;
    [SerializeField] private Bootstrap _gameManager;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        if (_popup == null)
        {
            Debug.LogError("LeaderboardPopupToggle: Popup is not assigned.", this);
            enabled = false;
            return;
        }

        if (_leaderboardAPI == null)
            _leaderboardAPI = FindObjectOfType<LeaderboardAPI>();
        if (_gameManager == null)
            _gameManager = FindObjectOfType<Bootstrap>();

        _popup.SetActive(false);
        _button.onClick.AddListener(TogglePopup);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(TogglePopup);
    }

    private void TogglePopup()
    {
        bool opening = !_popup.activeSelf;
        _popup.SetActive(opening);

        if (opening && _leaderboardAPI != null && _gameManager != null)
            StartCoroutine(SubmitScoreThenFetchLeaderboard());
    }

    private IEnumerator SubmitScoreThenFetchLeaderboard()
    {
        yield return _leaderboardAPI.SubmitScore(_gameManager.Username, _gameManager.XP);
        yield return _leaderboardAPI.GetLeaderboard();
    }
}
