using UnityEngine;
using UnityEngine.UIElements;

public class UIScript : MonoBehaviour
{
    public LogicScript logic;
    private Label scoreLabel;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        scoreLabel = root.Q<Label>("LabelScore");

        scoreLabel.text = logic.playerScore.ToString();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (scoreLabel != null && logic != null)
        {
            scoreLabel.text = logic.playerScore.ToString();
        }
    }
}
