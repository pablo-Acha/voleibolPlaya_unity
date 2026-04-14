using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int playerScore = 0;
    public int aiScore = 0;
    private int playerTouches = 0;
    private int aiTouches = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI endText;

    public Transform ball;
    public Transform startPosition;
    void Start()
    {
        endText.gameObject.SetActive(false);
    }
    void Update()
    {
        scoreText.text = "IA " + aiScore + " - " + playerScore + " Jugador";

        if (playerScore >= 11)
            EndGame("GANASTE");

        if (aiScore >= 11)
            EndGame("GANO LA IA");
    }

    public void PointPlayer()
    {
        playerScore++;
        ResetBall();
    }

    public void PointAI()
    {
        aiScore++;
        ResetBall();
    }

    void ResetBall()
    {
        ball.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        ball.position = startPosition.position;
        
        playerTouches = 0;
        aiTouches = 0;
    }

    public void PlayerTouch()
    {
        playerTouches++;
        aiTouches = 0;

        if (playerTouches >= 4)
        {
            PointAI();
        }
    }

    public void AITouch()
    {
        aiTouches++;
        playerTouches = 0;

        if (aiTouches >= 4)
        {
            PointPlayer();
        }
    }
    void EndGame(string msg)
    {
        endText.text = msg;
        endText.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
}