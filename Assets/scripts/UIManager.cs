using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadTargetScene()
    {
        string sceneName = "SampleScene";
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("Scene name is not set!");
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void NewRunOnClick()
    {
        SceneManager.LoadScene("SampleScene");
    }
}


