using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] float maxHealth;
    [SerializeField] float currentHealth;
    [SerializeField] Image healthBar;
    [SerializeField] Image damageOverlay;
    [SerializeField] float maxDamageOverlayOpacity;
    float currentDamageOpacity;

    void Start()
    {
        currentHealth = maxHealth;
        damageOverlay.enabled = true;
    }

    void LateUpdate()
    {
        healthBar.fillAmount = currentHealth / maxHealth;
        float opacityLimit = (225f - maxDamageOverlayOpacity)/225f;
        currentDamageOpacity = opacityLimit - Mathf.Clamp01(currentHealth / maxHealth);

        Color overlayColor = damageOverlay.color;
        overlayColor.a = currentDamageOpacity;

        damageOverlay.color = overlayColor;
    }

    //Update this to handle enemy damage on bullet hit
    public void TakeDamage(float damageAmount)
    {
        //Play take damage sound here??
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            //Player dies here
        }
    }
}
