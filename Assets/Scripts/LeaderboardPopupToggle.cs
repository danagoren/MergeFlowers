using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LeaderboardPopupToggle : MonoBehaviour
{
    [SerializeField] private GameObject _popup;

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
        _popup.SetActive(!_popup.activeSelf);
    }
}
