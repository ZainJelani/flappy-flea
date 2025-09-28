using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public LogicScript logic;
    private TMP_Text scoreText;

    void Awake()
    {
        // Grab the TextMeshPro component on this GameObject
        scoreText = GetComponent<TMP_Text>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (logic != null && scoreText != null)
        {
            scoreText.text = logic.playerScore.ToString();
        }
    }
}
