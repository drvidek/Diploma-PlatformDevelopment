using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour, IStop, IRestart
{
    [SerializeField] private GameObject endPanel;

    [SerializeField] private TextMeshProUGUI labelCurrentScore, labelHighScore;

    private void Start()
    {
        Restart();
    }

    public void UpdateCurrentScore(int score)
    {
        labelCurrentScore.text = "Score: " + score.ToString();
    }

    public void UpdateCurrentHighscore(int highscore)
    {
        labelHighScore.text = "Highscore: " + highscore.ToString();
    }

    public void Stop()
    {
        endPanel.SetActive(true);
    }

    public void Restart()
    {
        UpdateCurrentScore(0);
        endPanel.SetActive(false);
    }
}
