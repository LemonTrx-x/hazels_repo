using TMPro;
using UnityEngine;

public class ChangeKeyText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public string keyboardKey;
    public string gamepadKey;

    void Update()
    {
        ChangeSkipText();
    }

    public void ChangeSkipText()
    {
        if (GameManager.Instance.input.currentControlScheme == "Gamepad")
        {
            text.text = gamepadKey;
        }

        else
        {
            text.text = keyboardKey;
        }
    }
}
