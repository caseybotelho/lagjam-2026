using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public AudioSource menunMusic;
    public void PlayGame()
    {
        menunMusic.Stop();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("ExitPlaymode! (Quit does not work in editor)");
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
