using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public GameObject playerhero;
    public GameObject playerenemy;

    public GameObject heroWinPanel;
    public GameObject enemyWinPanel;

    private bool gameEnded = false;

    void Start()
    {
        heroWinPanel.SetActive(false);
        enemyWinPanel.SetActive(false);
    }

    void Update()
    {
        if (gameEnded) return;

        if (playerhero.GetComponent<HeroPlayer>().herohealth <= 0)
        {
            gameEnded = true;
            enemyWinPanel.SetActive(true);
        }
        else if (playerenemy.GetComponent<EnemyPlayer>().herohealth <= 0)
        {
            gameEnded = true;
            heroWinPanel.SetActive(true);
        }
    }
}
