using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Tracking")]
    public int totalZombies = 0;

    public int zombiesRemaining = 0;
    public int candiesEaten = 0;

    [Header("Sound Stage Limit")]
    public int maxSoundStages = 5;

    [Header("UI")] public UIController ui;
    private bool gameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        if (ui != null)
        {
            ui.UpdateZombieCount(zombiesRemaining);
            ui.UpdateCandyCount(candiesEaten);
            ui.UpdateStageCount(maxSoundStages);
        }
        else
        {
            Debug.LogWarning("GameManager: UI reference is missing.");
        }
    }

    // ------------------------------- // Zombie events // ------------------------------- 
    public void RegisterZombie()
    {
        totalZombies++; zombiesRemaining++;
        if (ui != null) ui.UpdateZombieCount(zombiesRemaining);
    }

    public void ZombieDiedOrExited()
    {
        zombiesRemaining--;
        if (ui != null) ui.UpdateZombieCount(zombiesRemaining);
        if (zombiesRemaining <= 0) TriggerGameOver();
    }

    // ------------------------------- // Candy eaten // ------------------------------- 
    public void CandyEaten()
    {
        candiesEaten++;
        if (ui != null) ui.UpdateCandyCount(candiesEaten);
    }

    // ------------------------------- // Sound Stage Placement // ------------------------------- 
    public bool CanPlaceStage()
    {
        return maxSoundStages > 0;
    }

    public void UseStage()
    {
        maxSoundStages--;
        if (ui != null) ui.UpdateStageCount(maxSoundStages);
    }

    // ------------------------------- // Game Over // ------------------------------- 
    private void TriggerGameOver()
    {
        if (gameOver) return;
        gameOver = true; if (ui != null) ui.ShowGameOver();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        ui.HideGameOver();
    }
}