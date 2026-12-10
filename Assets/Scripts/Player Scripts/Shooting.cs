using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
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
    [SerializeField] float fireRate = 10f;
    [SerializeField] float minShake = 0.5f;
    [SerializeField] float maxShake = 1.5f;
    [SerializeField] float timeToMaxShake = 1.5f;
    [SerializeField] float shakeRecoveryTime = 0.3f;
    float heat;
    float nextFireTime;
    bool shootHeldDown;

    [Space]
    [SerializeField] float damageAmount;
    [SerializeField] Camera mainCamera;
    [SerializeField] float raycastDistance;
    [SerializeField] LayerMask enemyLayers;
    [SerializeField] LayerMask decalLayers;
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] CinemachineImpulseSource cinemachineImpulseSource;

    [Space]
    [SerializeField] DecalProjector bulletDecalPrefab;
    [SerializeField] float bulletDecalLifetime;
    [SerializeField] float decalOffset;

    [Header("ADS Settings")]
    [SerializeField] GameObject adsCamera;
    [SerializeField] GameObject defaultCamera;

    void OnValidate()
    {
        if (shootButton == null)
        {
            Debug.LogError($"{this} shoot button has not been assigned");
        }

        if (ADSButton == null)
        {
            Debug.LogError($"{this} ADS button has not been assigned");
        }

        if (reloadButton == null)
        {
            Debug.LogError($"{this} reload button has not been assigned");
        }

        if (adsCamera == null)
        {
            Debug.LogError($"{this} ADS Camera has not been assigned");
        }

        if (defaultCamera == null)
        {
            Debug.LogError($"{this} Default Follow Camera has not been assigned");
        }

        if (cinemachineImpulseSource == null)
        {
            cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
        }

        crosshair.color = crosshairColor;
    }

    void Update()
    {
        if (shootButton.action.IsPressed())
        {
            shootHeldDown = true;
        }
        else
        {
            shootHeldDown = false;
        }

        float target = shootHeldDown ? 1f : 0f;
        float duration = shootHeldDown ? timeToMaxShake : shakeRecoveryTime;
        heat = Mathf.MoveTowards(heat, target, Time.deltaTime / duration);

        if (shootHeldDown && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / fireRate;
            ShootLogic();
        }

        if (ADSButton.action.IsPressed())
        {
            EnableADS();
        }
        else
        {
            DisableADS();
        }
    }

    void ShootLogic()
    {
        //play shooting sound here
        Debug.Log($"Shoot!");
        muzzleFlash.Play();

        //Camera shake here
        float force = Mathf.Lerp(minShake, maxShake, heat);
        cinemachineImpulseSource.GenerateImpulseWithForce(force);

        //Fire raycast center of screen (where crosshair is)
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit enemyHitInfo, raycastDistance, enemyLayers))
        {
            Debug.Log("Hit object: " + enemyHitInfo.collider.name);
            //Use blood splatter here

            //reduce enemy health
            enemyHitInfo.transform.GetComponent<HealthSystem>().TakeDamage(enemyHitInfo.point, enemyHitInfo.normal, damageAmount);

            Debug.DrawLine(ray.origin, enemyHitInfo.point, Color.green);
        }
        else if (Physics.Raycast(ray, out RaycastHit inanimateHitInfo, raycastDistance, decalLayers))
        {
            //Use decals for non-enemy objects, like walls, etc
            //Consider pooling this
            Quaternion rot = Quaternion.LookRotation(-inanimateHitInfo.normal);
            DecalProjector decal = Instantiate(bulletDecalPrefab, inanimateHitInfo.point + (inanimateHitInfo.normal * decalOffset), rot);

            decal.transform.SetParent(inanimateHitInfo.transform, true);

            Destroy(decal, bulletDecalLifetime);

            Debug.DrawLine(ray.origin, inanimateHitInfo.point, Color.blue);
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * raycastDistance, Color.red);
        }
    }

    void EnableADS()
    {
        if (adsCamera.activeInHierarchy)
        {
            return;
        }

        defaultCamera.SetActive(false);
        adsCamera.SetActive(true);
    }

    void DisableADS()
    {
        if (defaultCamera.activeInHierarchy)
        {
            return;
        }

        adsCamera.SetActive(false);
        defaultCamera.SetActive(true);
    }
}
