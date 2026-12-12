using System;
using InfimaGames.LowPolyShooterPack;
using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] bool godMode;
    [SerializeField] float maxHealth;
    [SerializeField] float currentHealth;
    [SerializeField] float damageValue;
    [SerializeField] Image healthBar;
    [SerializeField] Image damageOverlay;
    [SerializeField] float maxDamageOverlayOpacity;
    [SerializeField] PlayerAudioManager playerAudioManager;
    float currentDamageOpacity;

    [Header("Items to disable on death")]
    [SerializeField] Movement movementScript;
    [SerializeField] Character characterScript;
    [SerializeField] CameraLook cameraLookScript; 

    void Start()
    {
        currentHealth = maxHealth;
        damageOverlay.enabled = true;
    }

    void LateUpdate()
    {
        float opacityLimit = (225f - maxDamageOverlayOpacity) / 225f;
        currentDamageOpacity = opacityLimit - Mathf.Clamp01(currentHealth / maxHealth);

        Color overlayColor = damageOverlay.color;
        overlayColor.a = currentDamageOpacity;

        damageOverlay.color = overlayColor;
    }

    public void RefillHealth()
    {
        currentHealth = maxHealth;
        healthBar.fillAmount = currentHealth / maxHealth;
    }

    void OnParticleCollision(GameObject other)
    {
        if(!godMode)
        {
            TakeDamage(damageValue);
        }
        
    }


    //doing this logic here, because it has the references I need
    void Update()
    {
        //I could use events for this, but I'm lazy
        if(GameManagerSingleton.Instance.GamePaused)
        {
            characterScript.enabled = false;
            movementScript.enabled = false;
            cameraLookScript.enabled = false;
        }
        else
        {
            characterScript.enabled = true;
            movementScript.enabled = true;
            cameraLookScript.enabled = true;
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
        healthBar.fillAmount = currentHealth / maxHealth;

        if (currentHealth <= 0)
        {
            Debug.Log($"You die here");
            //Player dies here
            GameManagerSingleton.Instance.AnnouncePlayerDeath();
            playerAudioManager.PlayDeathAudio();
            characterScript.enabled = false;
            movementScript.enabled = false;
            cameraLookScript.enabled = false;
        }
    }
}
