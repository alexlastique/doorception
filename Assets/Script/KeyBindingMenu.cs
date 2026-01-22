using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeyBindingMenu : MonoBehaviour
{
    public TextMeshProUGUI forwardKeyText;
    public TextMeshProUGUI backwardKeyText;
    public TextMeshProUGUI leftKeyText;
    public TextMeshProUGUI rightKeyText;
    public TextMeshProUGUI sprintKeyText;
    public TextMeshProUGUI interactKeyText;

    private bool isWaitingForKey = false;
    private KeyCode[] allKeyCodes;
    private string currentlyBinding = "";

    void Start()
    {
        allKeyCodes = System.Enum.GetValues(typeof(KeyCode)) as KeyCode[];
        UpdateKeyTexts();
    }

    void Update()
    {
        if (isWaitingForKey)
        {
            foreach (KeyCode keyCode in allKeyCodes)
            {
                if (Input.GetKeyDown(keyCode))
                {
                    AssignNewKey(keyCode);
                    isWaitingForKey = false;
                    break;
                }
            }
        }
    }

    void UpdateKeyTexts()
    {
        forwardKeyText.text = "Forward: " + InputManager.forward.ToString();
        backwardKeyText.text = "Backward: " + InputManager.backward.ToString();
        leftKeyText.text = "Left: " + InputManager.left.ToString();
        rightKeyText.text = "Right: " + InputManager.right.ToString();
        sprintKeyText.text = "Sprint: " + InputManager.sprint.ToString();
        interactKeyText.text = "Interact: " + InputManager.interact.ToString();
    }

    public void StartRebinding(string keyName)
    {
        isWaitingForKey = true;
        currentlyBinding = keyName;
    }

    void AssignNewKey(KeyCode newKey)
    {
        switch (currentlyBinding)
        {
            case "forward": InputManager.forward = newKey; break;
            case "backward": InputManager.backward = newKey; break;
            case "left": InputManager.left = newKey; break;
            case "right": InputManager.right = newKey; break;
            case "sprint": InputManager.sprint = newKey; break;
            case "interact": InputManager.interact = newKey; break;
        }
        InputManager.SaveKeyBindings();
        UpdateKeyTexts();
    }

    public void SaveAndReturn()
    {
        InputManager.SaveKeyBindings();
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
}