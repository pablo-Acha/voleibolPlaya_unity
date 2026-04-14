using UnityEngine;

public class BallPrediction : MonoBehaviour
{
    public Transform ball;
    public float groundY = 0f; 

    void Update()
    {
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        Vector3 ballPos = ball.position;
        Vector3 velocity = rb.linearVelocity;

        float time = SolveTimeToGround(ballPos.y, velocity.y);

        Vector3 futurePos = ballPos + velocity * time;

        futurePos.y = groundY + 0.05f;

        transform.position = futurePos;
    }

    float SolveTimeToGround(float y, float vy)
    {
        float g = Physics.gravity.y;

        float a = 0.5f * g;
        float b = vy;
        float c = y - groundY;

        float discriminant = b * b - 4 * a * c;

        if (discriminant < 0)
            return 0;

        float t1 = (-b + Mathf.Sqrt(discriminant)) / (2 * a);
        float t2 = (-b - Mathf.Sqrt(discriminant)) / (2 * a);

        return Mathf.Max(t1, t2);
    }
}