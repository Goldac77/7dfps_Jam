using UnityEngine;

public class MatchCameraRotation : MonoBehaviour
{
    [SerializeField] GameObject _camera;
    [SerializeField] GameObject _adsCamera;
    GameObject activeCamera;
    [SerializeField] GameObject _player;
    [SerializeField] GameObject _weaponParent;

    void Update()
    {
        if(_camera.activeInHierarchy)
        {
            activeCamera = _camera;
        }
        else
        {
            activeCamera = _adsCamera;
        }

        Vector3 cameraAngle = activeCamera.transform.localEulerAngles;

        _player.transform.rotation = Quaternion.Euler(0.0f, cameraAngle.y, 0.0f);

        _weaponParent.transform.rotation = Quaternion.Euler(cameraAngle);
    }
}
