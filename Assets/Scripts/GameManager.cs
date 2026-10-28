
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    public TextMeshProUGUI crystalCounterText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI gameStatusText;

    [Header("Crystal Progress")]
    public int totalCrystals;
    public int collectedCrystals;

    private bool gameFinished = false;
    private bool playerWon = false;

    public bool AllCrystalsCollected =>
        totalCrystals > 0 &&
        collectedCrystals >= totalCrystals;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        totalCrystals = FindObjectsByType<CrystalPickup>(FindObjectsSortMode.None).Length;

        collectedCrystals = 0;

        if (gameStatusText != null)
        {
            gameStatusText.gameObject.SetActive(false);
        }

        UpdateUI();
    }

    private void Update()
    {
        if (playerWon && Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
    }

    public void CollectCrystal()
    {
        if (gameFinished)
        {
            return;
        }

        if (collectedCrystals >= totalCrystals)
        {
            return;
        }

        collectedCrystals++;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (crystalCounterText != null)
        {
            crystalCounterText.text = "Crystals: " + collectedCrystals + " / " + totalCrystals;
        }

        if (objectiveText != null)
        {
            if (AllCrystalsCollected)
            {
                objectiveText.text = "All crystals collected! Both players reach the exit!";
            }
            else
            {
                objectiveText.text = "Collect all crystals!";
            }
        }
    }

    public void PlayerDied()
    {
        if (gameFinished)
        {
            return;
        }

        gameFinished = true;

        FreezePlayers();

        if (gameStatusText != null)
        {
            gameStatusText.gameObject.SetActive(true);
            gameStatusText.text =
                "GAME OVER!\nRestarting...";
        }

        Debug.Log("Player died! Restarting level.");

        StartCoroutine(RestartAfterDeath());
    }

    private IEnumerator RestartAfterDeath()
    {
        yield return new WaitForSeconds(1.5f);

        RestartLevel();
    }

    public void WinLevel()
    {
        if (gameFinished || !AllCrystalsCollected)
        {
            return;
        }

        gameFinished = true;
        playerWon = true;

        FreezePlayers();

        if (gameStatusText != null)
        {
            gameStatusText.gameObject.SetActive(true);
            gameStatusText.text =
                "YOU WIN!\nPress R to Restart";
        }

        if (objectiveText != null)
        {
            objectiveText.text = "Level Complete!";
        }

        Debug.Log("Both players escaped! You win!");
    }

    private void FreezePlayers()
    {
        PlayerMovement2D[] players = FindObjectsByType<PlayerMovement2D>(FindObjectsSortMode.None);

        foreach (PlayerMovement2D player in players)
        {
            player.enabled = false;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }
        }
    }

    private void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
