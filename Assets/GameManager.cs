using UnityEngine;
using System.Collections;
using TMPro; 

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance; 
    
    [Header("Referenzen")]
    public GameObject zombiePrefab; 
    public Transform[] spawnPoints; 
    public TextMeshProUGUI waveText; 
    public TextMeshProUGUI scoreText;

    [Header("Wellen-Einstellungen")]
    public int baseEnemiesPerWave = 8;  
    public float timeBetweenWaves = 5f; 
    public float spawnDelay = 1f;      

    [Header("Spiel-Logik")]
    public int score = 0;
    
    [Header("Zombie Speed Scaling")]
    public float wave1MinSpeed = 0.5f;
    public float wave1MaxSpeed = 2.5f;
    public float speedIncreasePerWave = 0.1f;
    public float absoluteMaxSpeed = 6.0f;

    public int currentWave = 0; // public für Score
    private int enemiesToSpawnThisWave = 0;
    private int enemiesKilledThisWave = 0;
    private bool isWaveActive = false;
  
    void Awake()
    {
        if (Instance == null) {
            Instance = this; 
        } else {
            Destroy(gameObject);
            return;
        }
        Time.timeScale = 1f;
    }

    void Start()
    {
        // UI initialisieren
        currentWave = 0;
        score = 0;
        UpdateScoreUI();
        waveText.text = "Welle: 0";
        
        StartCoroutine(StartNextWave());
    }
    
    public void ActivateSimpleNuke()
    {
        Debug.Log("NUKE AKTIVIERT! Töte alle lebenden Zombies.");
        ZombieAI[] existingZombies = FindObjectsOfType<ZombieAI>();
        foreach (ZombieAI zombie in existingZombies)
        {
            if (zombie.enabled)
            {
                zombie.TakeDamage(99999); 
            }
        }
    }
    
    IEnumerator StartNextWave()
    {
        if (isWaveActive) yield break; 
        isWaveActive = true; 

        if (currentWave > 0)
        {
            Debug.Log("GAMEMANAGER: Welle " + currentWave + " geschafft! Warte " + timeBetweenWaves + " Sek...");
            yield return new WaitForSeconds(timeBetweenWaves);
        }

        currentWave++;
        waveText.text = "Welle: " + currentWave;
        
        enemiesKilledThisWave = 0;
        enemiesToSpawnThisWave = baseEnemiesPerWave * currentWave;
        
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        Debug.Log("GAMEMANAGER: Starte Welle " + currentWave + ". Spawne " + enemiesToSpawnThisWave + " Zombies.");
        for (int i = 0; i < enemiesToSpawnThisWave; i++)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)]; // Random Spawn
            GameObject zombieObj = Instantiate(zombiePrefab, spawnPoint.position, spawnPoint.rotation); // Erstellt Instanz von Zombie mit vorher gelegten Spawn
            ZombieAI zombieAI = zombieObj.GetComponent<ZombieAI>();
            zombieAI.health += (currentWave - 1); // Gesundheit wird erhöht passend zur Welle
            float currentMinSpeed = wave1MinSpeed + (currentWave - 1) * speedIncreasePerWave;
            float currentMaxSpeed = wave1MaxSpeed + (currentWave - 1) * speedIncreasePerWave;
            currentMinSpeed = Mathf.Min(currentMinSpeed, absoluteMaxSpeed);
            currentMaxSpeed = Mathf.Min(currentMaxSpeed, absoluteMaxSpeed);
            float randomSpeed = Random.Range(currentMinSpeed, currentMaxSpeed); // Zufällige Speed
            zombieAI.moveSpeed = randomSpeed; // Zufällige Speed wird hier erst gesetzt
            if (spawnDelay > 0)
            {
                yield return new WaitForSeconds(spawnDelay); // Spawn Delay
            }
        }
        Debug.Log("GAMEMANAGER: Spawnen von Welle " + currentWave + " beendet.");
    }

    public void ZombieDied()
    {
        if (!isWaveActive) return; 
        enemiesKilledThisWave++;
        AddScore(10); // Score wird hier hinzugefügt
        Debug.Log("GAMEMANAGER: Ein Zombie ist tot. (" + enemiesKilledThisWave + " / " + enemiesToSpawnThisWave + ")");
        
        if (enemiesKilledThisWave >= enemiesToSpawnThisWave)
        {
            isWaveActive = false; 
            StartCoroutine(StartNextWave());
        }
    }
    
    public void AddScore(int pointsToAdd)
    {
        score += pointsToAdd;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
            scoreText.text = "Score: " + score;
    }
}