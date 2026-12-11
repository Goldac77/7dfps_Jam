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
    [SerializeField] PlayerAudioManager playerAudioManager;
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


    //doing this logic here, because it has the references I need
    void Update()
    {
        //I could use events for this, but I'm lazy
        if(GameManagerSingleton.Instance.GamePaused)
        {
            characterController.enabled = false;
            scripts.SetActive(false);
            thirdPersonController.enabled = false;
        }
        else
        {
            characterController.enabled = true;
            scripts.SetActive(true);
            thirdPersonController.enabled = true;
        }
    }

    //Update this to handle enemy damage on bullet hit
    public void TakeDamage(float damageAmount)
    {
        if(GameManagerSingleton.Instance.PlayerDead)
        {
            return;
        }

        playerAudioManager.PlayDamageAudio();
        
        //Play take damage sound here??
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            Debug.Log($"You die here");
            characterController.enabled = false;
            scripts.SetActive(false);
            thirdPersonController.enabled = false;
            //Player dies here
            GameManagerSingleton.Instance.AnnouncePlayerDeath();
            playerAudioManager.PlayDeathAudio();
        }
    }
}
