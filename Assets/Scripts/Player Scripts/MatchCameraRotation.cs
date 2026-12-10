using StarterAssets;
using Unity.Cinemachine;
using UnityEngine;

public class MatchCameraRotation : MonoBehaviour
{
    [SerializeField] GameObject _camera;
    [SerializeField] GameObject _adsCamera;
    GameObject activeCamera;
    [SerializeField] GameObject _player;
    [SerializeField] GameObject _weaponParent;

    [Header("Bob Settings")]
    [SerializeField] ThirdPersonController thirdPersonController;
    [SerializeField] float maxAmplitude = 1f;
    [SerializeField] float defaultAmplitude;
    [SerializeField] float maxFrequencyGain = 2.5f;
    [SerializeField] float defaultFrequencyGain;

    void Update()
    {
        if (_camera.activeInHierarchy)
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

        HandleBob(activeCamera);
    }

    void OnValidate()
    {
        if(thirdPersonController == null)
        {
            thirdPersonController = FindFirstObjectByType<ThirdPersonController>();
        }

        defaultAmplitude = _camera.GetComponent<CinemachineBasicMultiChannelPerlin>().AmplitudeGain;
        defaultFrequencyGain = _camera.GetComponent<CinemachineBasicMultiChannelPerlin>().FrequencyGain;
    }

    void HandleBob(GameObject activeCam)
    {
        var noiseChannel = activeCam.GetComponent<CinemachineBasicMultiChannelPerlin>();

        if (thirdPersonController.shouldBob)
        {  
            noiseChannel.AmplitudeGain = maxAmplitude;
            noiseChannel.FrequencyGain = maxFrequencyGain;
        }
        else
        {
            noiseChannel.AmplitudeGain = defaultAmplitude;
            noiseChannel.FrequencyGain = defaultFrequencyGain;
        }

    }
}
