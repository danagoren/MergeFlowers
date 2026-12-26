using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class UsernameTextEditor : MonoBehaviour
{
    private Bootstrap _gameManager;
    private InputField _inputField;

    private void Start()
    {
        var text = GetComponent<Text>();
        _gameManager = FindObjectOfType<Bootstrap>();
        if (_gameManager == null)
        {
            Debug.LogError("UsernameTextEditor: Could not find GameManager.", this);
            enabled = false;
            return;
        }

        _inputField = GetComponent<InputField>();
        if (_inputField == null)
            _inputField = gameObject.AddComponent<InputField>();

        _inputField.transition = Selectable.Transition.None;
        _inputField.targetGraphic = text;
        _inputField.textComponent = text;
        _inputField.lineType = InputField.LineType.SingleLine;
        _inputField.SetTextWithoutNotify(_gameManager.Username);
        _inputField.onValueChanged.AddListener(OnUsernameChanged);
    }

    private void Update()
    {
        if (_gameManager != null && _inputField != null && _inputField.text != _gameManager.Username)
            _inputField.SetTextWithoutNotify(_gameManager.Username);
    }

    private void OnDestroy()
    {
        if (_inputField != null)
            _inputField.onValueChanged.RemoveListener(OnUsernameChanged);
    }

    private void OnUsernameChanged(string value)
    {
        _gameManager.Username = value;
    }
}
