using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] AiNavigation aiNavigation;
    [SerializeField] float maxHealth;
    float currentHealth;
    [SerializeField] Image healthBar;
    [SerializeField] BillboardCanvas billboardCanvas;
    [SerializeField] float damageStaggerDuration = 1f;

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
        healthBar.fillAmount = currentHealth/maxHealth;
    }

    //Update this to handle enemy damage on bullet hit
    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        aiNavigation.ReactToDamage(damageStaggerDuration);

        if(currentHealth <= 0)
        {
            //Destroy enemy here. Make em explode??
            Destroy(gameObject);
        }
    }
}
