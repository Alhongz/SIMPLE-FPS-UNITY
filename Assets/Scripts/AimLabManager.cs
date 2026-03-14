using UnityEngine;
using TMPro;

public class AimLabManager : MonoBehaviour
{
    public static AimLabManager Instance { get; private set; }

    [Header("Game Settings")]
    public float gameDuration = 60f;
    private float timeRemaining;
    public bool isGameActive;

    [Header("UI Panels")]
    public GameObject mainMenuUI;
    public GameObject inGameUI;
    public GameObject gameOverUI;

    [Header("UI Texts")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI finalScoreText;

    [Header("Target Settings")]
    public GameObject targetPrefab;
    public BoxCollider spawnArea;
    
    private GameObject currentTarget;
    private int score;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        isGameActive = false;

        mainMenuUI.SetActive(true);
        inGameUI.SetActive(false);
        gameOverUI.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartAimLabGame()
    {
        score = 0;
        timeRemaining = gameDuration;
        isGameActive = true;

        mainMenuUI.SetActive(false);
        inGameUI.SetActive(true);
        gameOverUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        UpdateUI();
        SpawnNewTarget();
    }

    private void Update()
    {
        if (!isGameActive) return;

        timeRemaining -= Time.deltaTime;
        UpdateUI();

        if (timeRemaining <= 0)
        {
            EndGame();
        }
    }

    public void TargetHit()
    {
        if (!isGameActive) return;

        score += 10;
        UpdateUI();
        SpawnNewTarget();
    }

    private void SpawnNewTarget()
    {
        if (currentTarget != null) Destroy(currentTarget);

        Bounds bounds = spawnArea.bounds;
        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomY = Random.Range(bounds.min.y, bounds.max.y);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        Vector3 randomPosition = new Vector3(randomX, randomY, randomZ);
        currentTarget = Instantiate(targetPrefab, randomPosition, Quaternion.identity);
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining).ToString();
    }

    private void EndGame()
    {
        isGameActive = false;
        if (currentTarget != null) Destroy(currentTarget);

        inGameUI.SetActive(false);
        gameOverUI.SetActive(true);
        
        if (finalScoreText != null) finalScoreText.text = "Final Score: " + score;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void QuitGame()
    {
        Debug.Log("Keluar dari Game!");
   
        Application.Quit(); 

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}