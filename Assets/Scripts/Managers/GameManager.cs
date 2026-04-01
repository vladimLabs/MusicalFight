using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayableDirector timelineDirector;
    [SerializeField] private PlayableAsset enemyPatternTimeline;
    [SerializeField] private PlayerController player;
    [SerializeField] private EnemyController enemy;
    
    [Header("UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private Button restartButton;
    
    [Header("Settings")]
    [SerializeField] private bool loopTimeline = true;
    
    private bool isGameActive = true;
    private float gameStartTime;
    
    void Awake()
    {
        if (FindObjectsOfType<GameManager>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        
        InitializeUI();
    }
    
    void Start()
    {
        if (resultPanel != null) resultPanel.SetActive(false);
        
        if (timelineDirector != null)
        {
            timelineDirector.timeUpdateMode = DirectorUpdateMode.DSPClock;
            if (enemyPatternTimeline != null)
            {
                timelineDirector.playableAsset = enemyPatternTimeline;
                if (loopTimeline) timelineDirector.extrapolationMode = DirectorWrapMode.Loop;
            }
        }
        
        if (player != null) player.OnDeath += () => EndGame(false);
        if (enemy != null) enemy.OnDeath += () => EndGame(true);
        
        StartGame();
    }
    
    private void InitializeUI()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
            restartButton.gameObject.SetActive(false);
        }
    }
    
    private void StartGame()
    {
        gameStartTime = Time.time;
        isGameActive = true;
        
        if (timelineDirector != null)
        {
            timelineDirector.Play();
        }
        
    }
    
    public void EndGame(bool playerWon)
    {
        if (!isGameActive) return;
        isGameActive = false;
        
        if (timelineDirector != null && timelineDirector.state == PlayState.Playing)
        {
            timelineDirector.Stop();
        }
        
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
            
            if (playerWon)
            {
                resultText.text = "VICTORY!";
                statsText.text = $"You defeated the enemy!\nFinal HP: {player?.CurrentHealth}/{player?.GetComponent<PlayerController>()?.maxHealth}\n" +
                                 $"Time: {Time.time - gameStartTime:F1} seconds";
            }
            else
            {
                resultText.text = "DEFEAT!";
                statsText.text = $"The enemy has bested you...\nFinal HP: {player?.CurrentHealth}/{player?.GetComponent<PlayerController>()?.maxHealth}\n" +
                                 $"Try to attack in rhythm!";
            }
        }
        
        if (restartButton != null) restartButton.gameObject.SetActive(true);
        
        Debug.Log($"[GameManager] Game ended. Player won: {playerWon}");
    }
    
    public void RestartGame()
    {
        Debug.Log("[GameManager] Restarting game...");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
    
    private void OnDestroy()
    {
        if (player != null) player.OnDeath -= () => EndGame(false);
        if (enemy != null) enemy.OnDeath -= () => EndGame(true);
        if (restartButton != null) restartButton.onClick.RemoveListener(RestartGame);
    }
}