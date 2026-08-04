using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public GameObject weaponModel;
    public Transform firePoint;
    public float damage = 25f;
    public float range = 100f;
    public float fireRate = 0.15f; // Fast fire rate like Doom
    public float recoilForce = 2f;

    [Header("Effects")]
    public ParticleSystem muzzleFlash;
    public GameObject impactEffect;

    private float nextFireTime = 0f;
    private Animator animator;
    private Camera fpsCamera;

    void Start()
    {
        fpsCamera = GetComponentInParent<Camera>();
        animator = weaponModel.GetComponent<Animator>();
        
        if (weaponModel != null)
            weaponModel.SetActive(true);
    }

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        // Simple weapon sway
        if (weaponModel != null)
        {
            float swayX = Mathf.Sin(Time.time * 2f) * 0.02f;
            float swayY = Mathf.Cos(Time.time * 3f) * 0.02f;
            weaponModel.transform.localPosition = new Vector3(0.5f + swayX, -0.4f + swayY, 1f);
        }
    }

    void Shoot()
    {
        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (animator != null)
            animator.SetTrigger("Shoot");

        RaycastHit hit;
        if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.forward, out hit, range))
        {
            Debug.Log("Hit: " + hit.transform.name);

            Enemy enemy = hit.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            if (impactEffect != null)
            {
                GameObject impact = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 2f);
            }
        }

        // Apply recoil
        transform.Rotate(-recoilForce, 0, 0);
    }
}
