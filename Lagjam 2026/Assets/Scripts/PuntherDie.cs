using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuntherDie : MonoBehaviour, IInteractable
{

    public void OnClickAction()
    {
        if (SceneManager.GetActiveScene().name == "Act 1") {
            SceneManager.LoadScene("Act 2");
        }
        if (SceneManager.GetActiveScene().name == "Act 2") {
            SceneManager.LoadScene("Act 3");
        }
        if (SceneManager.GetActiveScene().name == "Act 3") {
            SceneManager.LoadScene("Finale");
        }

    }

}
