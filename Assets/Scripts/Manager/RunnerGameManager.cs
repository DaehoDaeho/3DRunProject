using UnityEngine;

public class RunnerGameManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    private bool isOver = false;

    private void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (isOver == true)
        {
            return;
        }

        isOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}
