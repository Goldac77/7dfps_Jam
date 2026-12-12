using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{

    public static SceneController instance;
    private void Awake() {
        DontDestroyOnLoad(gameObject);
        instance = this;
    }
    public Image image;

    public static async void ChangeSceneWithName(string name)=>ChangeScene(SceneManager.GetSceneByName(name).buildIndex);
    public static async void ChangeScene(int index)
    {
        instance.image.color = Color.clear;
        instance.image.CrossFadeAlpha(0,2,false);
        await Awaitable.WaitForSecondsAsync(2);

        instance.image.color = Color.black;
        await SceneManager.LoadSceneAsync(index);

        instance.image.CrossFadeAlpha(0,1,false);

        instance.image.color = Color.clear;
    }
}
