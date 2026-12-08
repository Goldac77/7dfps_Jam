using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] float maxHealth;
    [SerializeField] float currentHealth;
    [SerializeField] Image healthBar;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void LateUpdate()
    {
        healthBar.fillAmount = currentHealth / maxHealth;
    }

    //Update this to handle enemy damage on bullet hit
    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            //Player dies here
        }
    }
}
