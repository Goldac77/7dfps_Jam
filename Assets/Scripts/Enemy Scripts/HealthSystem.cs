using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] AiNavigation aiNavigation;
    [SerializeField] ParticleSystem damageParticle;
    [SerializeField] ParticleSystem deathParticle;
    [SerializeField] float maxHealth;
    float currentHealth;
    [SerializeField] Image healthBar;
    [SerializeField] BillboardCanvas billboardCanvas;
    [SerializeField] float damageStaggerDuration = 1f;
    [SerializeField] EnemyAudioManager enemyAudioManager;

    public Action<GameObject> OnDeath;
    public void AssignCamera(Transform camera)
    {
        billboardCanvas.AssignBillboardCamera(camera);
    }

    void OnEnable()
    {
        currentHealth = maxHealth;
    }

    void LateUpdate()
    {
        healthBar.fillAmount = currentHealth / maxHealth;
    }

    //Update this to handle enemy damage on bullet hit
    public void TakeDamage(Vector3 point, Vector3 normal, float damageAmount)
    {
        currentHealth -= damageAmount;
        enemyAudioManager.PlayDamageAudio();
        PlayBlood(point, normal);
        aiNavigation.ReactToDamage(damageStaggerDuration);

        if (currentHealth <= 0)
        {
            //Destroy enemy here. Make em explode??
            DeathSequence();
        }
    }

    void PlayBlood(Vector3 point, Vector3 normal)
    {
        damageParticle.transform.SetPositionAndRotation(point, Quaternion.LookRotation(normal));
        damageParticle.gameObject.SetActive(true);

        // Restart, in case it's still playing from the last shot
        damageParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        damageParticle.Play(true);
    }

    void DeathSequence()
    {
        enemyAudioManager.PlayDeathAudio();
        deathParticle.transform.SetParent(null);
        deathParticle.Play();

        OnDeath?.Invoke(gameObject);

        Destroy(gameObject);
    }
}
