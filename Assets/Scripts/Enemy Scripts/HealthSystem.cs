using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] float maxHealth;
    [SerializeField] float currentHealth;
    [SerializeField] Image healthBar;
    [SerializeField] BillboardCanvas billboardCanvas;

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

        if(currentHealth <= 0)
        {
            //Destroy enemy here. Make em explode??
            Destroy(gameObject);
        }
    }
}
