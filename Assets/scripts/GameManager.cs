using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject playerPrefab;
    public GameObject ghostPrefab;
    public GameObject startTile;
    public float yElevation = 0.8f;
    public int maxPlayerHealth = 3;

    public GameObject spawnedPlayer;
    public GameObject playerGhost;
    public int turnCount = 0;
    public GameObject healthPrefab;
    public Transform healthLocation;
    public TextMeshProUGUI stepText;
    public int currentLevel = 1; 
    public int maxSteps = 100;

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
        SpawnPlayer(maxPlayerHealth, new List<MovementEntry>());
    }
    public void SpawnPlayer(int livesLeft, List<MovementEntry> ghostSteps){
        if (PlayerManager.Instance != null)
        {

            Destroy(PlayerManager.Instance.gameObject);
            
        }
        if (ghostSteps.Count != 0)
        {
            Vector3 spawnPos = startTile.transform.position;
            spawnPos.y += yElevation;
            playerGhost = Instantiate(ghostPrefab, spawnPos, Quaternion.identity);
            playerGhost.GetComponent<PlayerMovement>().Initialize(ghostSteps);
        }
        if (playerPrefab != null && startTile != null)
        {
            Vector3 spawnPos = startTile.transform.position;
            spawnPos.y += yElevation;
            spawnedPlayer = null;
            spawnedPlayer = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
            spawnedPlayer.GetComponent<PlayerManager>().currentHealth = livesLeft;
            SpawnHealthHearts(livesLeft);
            stepText.text = maxSteps.ToString();
            
        }
        else
        {
            Debug.LogWarning("Player prefab or Start Tile is not assigned.");
        }
    }
    public void UpdateStepText(int steps)
    {
        int stepsLeft = maxSteps - spawnedPlayer.GetComponent<PlayerMovement>().StepCount;
        if (stepsLeft <= 0) spawnedPlayer.GetComponent<PlayerManager>().DieAndReset();
        stepText.text = stepsLeft.ToString();
    }
    private void SpawnHealthHearts(int count)
    {
        float spacing = 50.0f;

        foreach (Transform child in healthLocation)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(-i * spacing, 0, 0);
            Instantiate(healthPrefab, healthLocation.position + offset, Quaternion.identity, healthLocation);
        }
    }


    public void DeductLifeAndRespawnPlayer()
    {
        PlayerManager.Instance.TakeDamage(1);
    }
}
