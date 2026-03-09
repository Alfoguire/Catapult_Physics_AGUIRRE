using UnityEngine;

public class CatapultController : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform launchPoint;
    public Transform catapultArm;
    public float launchForce = 20f;
    public float sensitivity = 2f;

    public float cooldownTime = 1.5f;
    public float nextFireTime = 0f;

    private float rotationX = 0f;

    void Update()
    {
        rotationX -= Input.GetAxis("Mouse Y") * sensitivity;
        rotationX = Mathf.Clamp(rotationX, -60f, 0f);

        catapultArm.localRotation = Quaternion.Euler(rotationX, 0, 0);

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + cooldownTime;
        }
    }

    void Shoot()
    {
        GameObject projectile = Instantiate(projectilePrefab, launchPoint.position, launchPoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = launchPoint.forward * launchForce;

        Destroy(projectile, 5f); 
    }
}