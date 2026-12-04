using UnityEngine;

public class MatchCameraRotation : MonoBehaviour
{
    [SerializeField] GameObject _camera;
    [SerializeField] GameObject _player;
    [SerializeField] GameObject _weaponParent;

    void Update()
    {
        Vector3 cameraAngle = _camera.transform.localEulerAngles;

        _player.transform.rotation = Quaternion.Euler(0.0f, cameraAngle.y, 0.0f);

        _weaponParent.transform.rotation = Quaternion.Euler(cameraAngle);
    }
}
