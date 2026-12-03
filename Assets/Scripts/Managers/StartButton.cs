using UnityEngine;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

public class StartButton : MonoBehaviour // Handwritten
{
    bool isLoadingScene;

    public void LoadNextScene()
    {
        if (isLoadingScene)
            return;

        int currentBuildIndex = UnitySceneManager.GetActiveScene().buildIndex;
        int nextBuildIndex = currentBuildIndex + 1;

        isLoadingScene = true;
        Time.timeScale = 1f;
        UnitySceneManager.LoadScene(nextBuildIndex);
    }
}
