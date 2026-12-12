using InfimaGames.LowPolyShooterPack;
using UnityEngine;

public class GameHelper : MonoBehaviour
{
    public static Transform Character;

    void Awake()
    {
        //Trying to find Character Transform By Any Attached Script to Character.
        Character = FindAnyObjectByType<Movement>().transform;
    }

    public void CallFractureBatched(Transform parent)
    {
        foreach (var item in parent.GetComponentsInChildren<Fracture>())
        {
            item.CauseFracture();
        }
    }

    public void ChangeScene(int index)
    {
        SceneController.ChangeScene(index);
    }
    public void ChangeSceneWithName(string name)=>SceneController.ChangeSceneWithName(name);
}
