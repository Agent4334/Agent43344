using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float armor = 0f;

    [Header("UI References")]
    public Slider healthSlider;
    public Slider armorSlider;
    public GameObject deathScreen;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (armorSlider != null)
        {
            armorSlider.maxValue = 100f;
            armorSlider.value = armor;
        }

        if (deathScreen != null)
            deathScreen.SetActive(false);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        // Armor absorbs some damage
        float damageAfterArmor = amount;
        if (armor > 0)
        {
            float armorAbsorb = Mathf.Min(armor, amount * 0.5f);
            armor -= armorAbsorb;
            damageAfterArmor = amount - armorAbsorb;
            
            if (armorSlider != null)
                armorSlider.value = armor;
        }

        currentHealth -= damageAfterArmor;
        Debug.Log("Player took damage: " + damageAfterArmor + ", Health: " + currentHealth);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void AddArmor(float amount)
    {
        armor = Mathf.Min(armor + amount, 100f);
        if (armorSlider != null)
            armorSlider.value = armor;
    }

    public void AddHealth(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (healthSlider != null)
            healthSlider.value = currentHealth;
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player died!");

        if (deathScreen != null)
            deathScreen.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable player controls
        GetComponent<PlayerController>().enabled = false;
        GetComponent<WeaponController>().enabled = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check for pickups
        Pickup pickup = collision.gameObject.GetComponent<Pickup>();
        if (pickup != null)
        {
            pickup.ApplyPickup(this);
        }
    }
}
