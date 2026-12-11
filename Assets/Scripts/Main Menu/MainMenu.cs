using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneLoaderSingleton.Instance.LoadScene(1);
        GameManagerSingleton.Instance.AnnounceGameStart();
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        Debug.Log("Player Quits");
#endif
    }

}
