using UnityEngine;

public class AIController : MonoBehaviour
{
    private bool hasJumped = false;
    public Transform ball;
    public float speed = 15f;
    public float jumpForce = 6f;

    private Rigidbody rb;
    public bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (ball.position.z > 0)
        {
            Vector3 directionToEnemy = Vector3.forward; // hacia el lado del jugador

            Vector3 target = ball.position + directionToEnemy * 2f;

            target.y = transform.position.y;
            Vector3 direction = (target - transform.position).normalized;

            rb.linearVelocity = new Vector3(direction.x * speed, rb.linearVelocity.y, direction.z * speed);

            if (Vector3.Distance(transform.position, ball.position) < 4f && isGrounded && !hasJumped)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                hasJumped = true;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            hasJumped = false; 
        }
    }
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}
