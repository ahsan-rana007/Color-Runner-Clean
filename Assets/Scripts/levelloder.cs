using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;

public class levelloder : MonoBehaviour
{
    void Start()
    {
        int i = SceneManager.sceneCountInBuildSettings;
        if (PlayerPrefs.GetInt("level") > i - 1)
        {
            SceneManager.LoadScene(PlayerPrefs.GetInt("THISLEVEL"));
        }
        else
        {
            SceneManager.LoadScene(PlayerPrefs.GetInt("level", 1));
        }

    }
}
