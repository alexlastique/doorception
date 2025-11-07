using UnityEngine;

public static class InputManager
{
    public static KeyCode forward = KeyCode.Z;
    public static KeyCode backward = KeyCode.S;
    public static KeyCode left = KeyCode.Q;
    public static KeyCode right = KeyCode.D;
    public static KeyCode sprint = KeyCode.A;
    public static KeyCode interact = KeyCode.E;

    public static void SaveKeyBindings()
    {
        PlayerPrefs.SetInt("KeyForward", (int)forward);
        PlayerPrefs.SetInt("KeyBackward", (int)backward);
        PlayerPrefs.SetInt("KeyLeft", (int)left);
        PlayerPrefs.SetInt("KeyRight", (int)right);
        PlayerPrefs.SetInt("KeySprint", (int)sprint);
        PlayerPrefs.SetInt("KeyInteract", (int)interact);
        PlayerPrefs.Save();
    }

    public static void LoadKeyBindings()
    {
        forward = (KeyCode)PlayerPrefs.GetInt("KeyForward", (int)KeyCode.Z);
        backward = (KeyCode)PlayerPrefs.GetInt("KeyBackward", (int)KeyCode.S);
        left = (KeyCode)PlayerPrefs.GetInt("KeyLeft", (int)KeyCode.Q);
        right = (KeyCode)PlayerPrefs.GetInt("KeyRight", (int)KeyCode.D);
        sprint = (KeyCode)PlayerPrefs.GetInt("KeySprint", (int)KeyCode.A);
        interact = (KeyCode)PlayerPrefs.GetInt("KeyInteract", (int)KeyCode.E);
    }
}