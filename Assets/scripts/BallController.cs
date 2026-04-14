using UnityEngine;

public class BallController : MonoBehaviour
{
    public float baseForce = 2f;
    public float jumpMultiplier = 2f;
    public GameManager gm;
    private float lastHitTime = 0f;
    void OnCollisionEnter(Collision collision)
    {
        if (Time.time - lastHitTime < 0.2f) return;

        lastHitTime = Time.time;

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("AI"))
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                gm.PlayerTouch();
            }
            else if (collision.gameObject.CompareTag("AI"))
            {
                gm.AITouch();
            }
            Rigidbody ballRb = GetComponent<Rigidbody>();
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();

            Vector3 direction = (transform.position - collision.transform.position).normalized;

            float playerSpeed = Mathf.Clamp(playerRb.linearVelocity.magnitude, 0f, 2f);

            PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
            AIController ai = collision.gameObject.GetComponent<AIController>();

            bool isInAir = false;

            if (pc != null)
            {
                isInAir = !pc.isGrounded;
            }
            else if (ai != null)
            {
                isInAir = ai.enabled; 
            }

            float jumpBoost = isInAir ? jumpMultiplier : 1f;

            float finalForce = baseForce + (playerSpeed * jumpBoost);

            ballRb.linearVelocity = Vector3.zero;

            Vector3 finalDirection = (direction + Vector3.up * 0.8f).normalized;

            ballRb.AddForce(finalDirection * finalForce, ForceMode.Impulse);
        }
    }
}