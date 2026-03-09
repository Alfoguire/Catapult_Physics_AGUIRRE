using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private Transform player;
    public float speed = 1.5f;
    private Rigidbody rb;
    public bool isStunned = false;

    void Start() {
        rb = GetComponent<Rigidbody>();
        GameObject pObj = GameObject.FindWithTag("Player");
        if (pObj != null) player = pObj.transform;
    }

    void FixedUpdate() {
        if (player == null) return;

        if (transform.position.y > 10f || transform.position.y < -5f) {
            Destroy(gameObject);
            return;
        }

        if (isStunned) return;

        float moveDirection = (player.position.z > transform.position.z) ? 1 : -1;
        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, moveDirection * speed);
    
        transform.position = new Vector3(player.position.x, transform.position.y, transform.position.z);
        }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Player")) {
            FindFirstObjectByType<GameManager>().TakeDamage();
            Destroy(gameObject); 
        }
    }
}