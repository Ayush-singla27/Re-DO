using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; set; }
    public int currentHealth;
    public GameObject spotLight;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance.gameObject);
        }

        Instance = this;
        if (GameManager.Instance.currentLevel == 1)
        {
            spotLight.GetComponent<Light>().spotAngle = 180f;
        }
        else if (GameManager.Instance.currentLevel == 2)
        {
            spotLight.GetComponent<Light>().spotAngle = 60f;
        }
        else if (GameManager.Instance.currentLevel == 3)
        {
            spotLight.GetComponent<Light>().spotAngle = 30f;
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        OnHealthReduced();
    }

    private void OnHealthReduced()
    {
        if (currentHealth <= 0)
        {
            DieAndReset();
        }
        else
        {
            List<MovementEntry> ghostSteps = this.gameObject.GetComponent<PlayerMovement>().movementHistory;
            GameManager.Instance.SpawnPlayer(currentHealth, ghostSteps);
        }
    }

    public void DieAndReset()
    {
        Debug.Log("Player died. Resetting...");
        SceneManager.LoadScene("Menu");
    }
}
