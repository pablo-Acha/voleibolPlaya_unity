using UnityEngine;

public class GroundTrigger : MonoBehaviour
{
    public bool isPlayerSide;
    public GameManager gm;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (isPlayerSide)
                gm.PointAI();
            else
                gm.PointPlayer();
        }
    }
}