using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Shooting : MonoBehaviour
{
    [SerializeField] Image crosshair;
    [SerializeField] Color crosshairColor = Color.white;

    [Header("Controls")]
    [SerializeField] InputActionReference shootButton;
    [SerializeField] InputActionReference ADSButton;
    [SerializeField] InputActionReference reloadButton;

    [Header("Shooting Settings")]
    [SerializeField] Camera mainCamera;
    [SerializeField] float raycastDistance;
    [SerializeField] LayerMask interactableLayers;
    [SerializeField] ParticleSystem muzzleFlash;

    void OnValidate()
    {
        if (shootButton == null)
        {
            Debug.LogWarning($"{this} shoot button has not been assigned");
        }

        if (ADSButton == null)
        {
            Debug.LogWarning($"{this} ADS button has not been assigned");
        }

        if (reloadButton == null)
        {
            Debug.LogWarning($"{this} reload button has not been assigned");
        }

        crosshair.color = crosshairColor;
    }

    void Update()
    {
        if (shootButton.action.WasPressedThisFrame())
        {
            Debug.Log($"Shoot!");
            muzzleFlash.Play();

            //Fire raycast center of screen (where crosshair is)
            Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            if (Physics.Raycast(ray, out RaycastHit hitInfo, raycastDistance, interactableLayers))
            {
                Debug.Log("Hit object: " + hitInfo.collider.name);

                Debug.DrawLine(ray.origin, hitInfo.point, Color.green);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * raycastDistance, Color.red);
            }

            //Add decal if raycast hit
        }
    }
}
