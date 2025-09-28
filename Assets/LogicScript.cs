using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public GameObject gameOverScreen;
    //private Label scoreLabel;

    public void addScore(int score)
    {
        if (!gameOverScreen.activeInHierarchy)
        {
            playerScore = playerScore + score;
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }
}
