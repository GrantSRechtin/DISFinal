using UnityEngine;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

[RequireComponent(typeof(Collider))]
public class NextLevelTrigger : MonoBehaviour // Handwritten
{
    private bool isLoadingScene;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInputHandler>() != null)
        {
            LoadNextScene();
        }
    }

    private void LoadNextScene()
    {
        if (isLoadingScene)
        {
            return;
        }

        int nextBuildIndex = UnitySceneManager.GetActiveScene().buildIndex + 1;
        if (nextBuildIndex <= 0 || nextBuildIndex >= UnitySceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("There is no next enabled scene in Build Settings.", this);
            return;
        }

        isLoadingScene = true;
        Time.timeScale = 1f;
        UnitySceneManager.LoadScene(nextBuildIndex);
    }

}
