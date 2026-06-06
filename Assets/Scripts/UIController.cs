using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Text zombieCountText;
    public Text candyCountText;
    public Text stageCountText;

    public GameObject gameOverPanel;

    public void UpdateZombieCount(int value)
    {
        zombieCountText.text = "Zombies: " + value;
    }

    public void UpdateCandyCount(int value)
    {
        candyCountText.text = "Candies Eaten: " + value;
    }

    public void UpdateStageCount(int value)
    {
        stageCountText.text = "Stages Left: " + value;
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void HideGameOver()
    {
        gameOverPanel.SetActive(false);
    }

    public void OnRestartButton()
{
    GameManager.Instance.RestartGame();
}

}
