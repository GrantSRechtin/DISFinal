using UnityEngine;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

public class StartButton : MonoBehaviour // Riley
{
    bool isLoadingScene;

    public void LoadNextScene()
    {
        if (isLoadingScene)
            return;

        int currentBuildIndex = UnitySceneManager.GetActiveScene().buildIndex;
        int nextBuildIndex = currentBuildIndex + 1;
        if (currentBuildIndex < 0 || nextBuildIndex >= UnitySceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("There is no next enabled scene in Build Settings.", this);
            return;
        }

        isLoadingScene = true;
        Time.timeScale = 1f;
        UnitySceneManager.LoadScene(nextBuildIndex);
    }
}
