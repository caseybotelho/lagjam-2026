using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public AudioSource menuMusic;
    public void PlayGame()
    {
        menuMusic.Stop();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        //SceneManager.LoadScene(SceneManager.GetActiveScene().1);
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
