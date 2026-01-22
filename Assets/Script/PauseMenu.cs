using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool isPaused = false;
    public GameObject pauseMenuUI;

    private CursorLockMode previousLockState;
    private bool previousVisibleState;

    void Start()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);

        // sauvegarde l'état initial du curseur (optionnel)
        previousLockState = Cursor.lockState;
        previousVisibleState = Cursor.visible;

        // si le gameplay utilise le pointeur verrouillé, on le verrouille au démarrage
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        // remettre le curseur à l'état de jeu
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        // libérer et afficher le curseur pour pouvoir cliquer sur l'UI
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;

        // avant de charger, rendre visible le curseur pour le menu principal
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("Menu");
    }
}