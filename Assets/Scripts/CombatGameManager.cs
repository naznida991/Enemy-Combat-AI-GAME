using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CombatGameManager : MonoBehaviour
{
    [Header("Gameplay References")]
    public PlayerHealth playerHealth;
    public EnemyHealth enemyHealth;
    public EnemyCombatAI enemyAI;

    [Header("HUD References")]
    public Slider playerHealthBar;
    public Slider enemyHealthBar;
    public TMP_Text playerHealthText;
    public TMP_Text enemyHealthText;
    public TMP_Text enemyStateText;
    public TMP_Text statusText;

    [Header("Result Panel")]
    public GameObject resultPanel;
    public TMP_Text resultText;

    private const string DefaultStatus = "WASD Move | Shift Sprint | Space Jump | F Attack";
    private bool gameOver;
    private float statusClearTime;

    void Awake()
    {
        Time.timeScale = 1f;
        gameOver = false;
        if (resultPanel != null) resultPanel.SetActive(false);
        if (statusText != null) statusText.text = DefaultStatus;
    }

    void OnEnable()
    {
        PlayerMeleeAttack.AttackResult += ShowStatus;
    }

    void OnDisable()
    {
        PlayerMeleeAttack.AttackResult -= ShowStatus;
    }

    void Update()
    {
        UpdateHUD();

        if (statusText != null && !gameOver && statusClearTime > 0f && Time.unscaledTime > statusClearTime)
        {
            statusText.text = DefaultStatus;
            statusClearTime = 0f;
        }

        if (gameOver) return;

        if (enemyHealth != null && enemyHealth.IsDead)
            EndGame("VICTORY! Guardian defeated.");
        else if (playerHealth != null && playerHealth.IsDead)
            EndGame("GAME OVER! The Guardian won.");
    }

    private void UpdateHUD()
    {
        if (playerHealth != null)
        {
            if (playerHealthBar != null)
            {
                playerHealthBar.maxValue = playerHealth.maxHealth;
                playerHealthBar.value = playerHealth.CurrentHealth;
            }
            if (playerHealthText != null)
                playerHealthText.text = "Player HP: " + playerHealth.CurrentHealth;
        }
        if (enemyHealth != null)
        {
            if (enemyHealthBar != null)
            {
                enemyHealthBar.maxValue = enemyHealth.maxHealth;
                enemyHealthBar.value = enemyHealth.CurrentHealth;
            }
            if (enemyHealthText != null)
                enemyHealthText.text = "Enemy HP: " + enemyHealth.CurrentHealth;
        }
        if (enemyAI != null && enemyStateText != null)
            enemyStateText.text = "Enemy State: " + enemyAI.CurrentState;
    }

    private void ShowStatus(string message)
    {
        if (statusText == null || gameOver) return;
        statusText.text = message;
        statusClearTime = Time.unscaledTime + 1.5f;
    }

    private void EndGame(string message)
    {
        gameOver = true;
        UpdateHUD();
        if (resultText != null) resultText.text = message;
        if (resultPanel != null) resultPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
