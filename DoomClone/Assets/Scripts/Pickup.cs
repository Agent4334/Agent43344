using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum PickupType { Health, Armor, Ammo }
    
    public PickupType pickupType;
    public float amount = 25f;
    public float rotationSpeed = 100f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.3f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Rotate pickup
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        
        // Bob up and down
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    public void ApplyPickup(PlayerHealth player)
    {
        switch (pickupType)
        {
            case PickupType.Health:
                player.AddHealth(amount);
                Debug.Log("Picked up health: " + amount);
                break;
            case PickupType.Armor:
                player.AddArmor(amount);
                Debug.Log("Picked up armor: " + amount);
                break;
            case PickupType.Ammo:
                // Could add ammo system here
                Debug.Log("Picked up ammo: " + amount);
                break;
        }

        // Destroy pickup after collection
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            ApplyPickup(player);
        }
    }
}
