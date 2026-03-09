using UnityEngine;

public partial class CatapultController : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform launchPoint;
    public float launchForce = 20f;
    public float sensitivity = 2f; 

    float rotationX = 0f;
    float rotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        rotationY += Input.GetAxis("Mouse X") * sensitivity;
        rotationX -= Input.GetAxis("Mouse Y") * sensitivity;
        rotationX = Mathf.Clamp(rotationX, -30f, 60f);

        transform.localRotation = Quaternion.Euler(0, rotationY, 0);
        launchPoint.parent.localRotation = Quaternion.Euler(rotationX, 0, 0);

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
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