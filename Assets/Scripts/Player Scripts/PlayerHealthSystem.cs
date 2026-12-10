using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] float maxHealth;
    [SerializeField] float currentHealth;
    [SerializeField] float damageValue;
    [SerializeField] Image healthBar;
    [SerializeField] Image damageOverlay;
    [SerializeField] float maxDamageOverlayOpacity;
    float currentDamageOpacity;

    [Header("Items to disable on death")]
    [SerializeField] CharacterController characterController;
    [SerializeField] GameObject scripts;
    [SerializeField] ThirdPersonController thirdPersonController;

    void Start()
    {
        currentHealth = maxHealth;
        damageOverlay.enabled = true;
    }

    void LateUpdate()
    {
        healthBar.fillAmount = currentHealth / maxHealth;
        float opacityLimit = (225f - maxDamageOverlayOpacity) / 225f;
        currentDamageOpacity = opacityLimit - Mathf.Clamp01(currentHealth / maxHealth);

        Color overlayColor = damageOverlay.color;
        overlayColor.a = currentDamageOpacity;

        damageOverlay.color = overlayColor;
    }

    void OnParticleCollision(GameObject other)
    {
        TakeDamage(damageValue);
    }

    //Update this to handle enemy damage on bullet hit
    public void TakeDamage(float damageAmount)
    {
        //Play take damage sound here??
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            Debug.Log($"You die here");
            characterController.enabled = false;
            scripts.SetActive(false);
            thirdPersonController.enabled = false;
            //Player dies here
        }
    }
}
