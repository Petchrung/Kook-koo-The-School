using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingSceneLoader : MonoBehaviour
{
    public void LoadEndingScene()
    {
        SceneManager.LoadScene("Cutscene");
    }
}