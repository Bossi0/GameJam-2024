using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int waveSize = 10; // Tamaño de la oleada
    [SerializeField] private float timeBetweenWaves = 5f; // Tiempo entre oleadas
    [SerializeField] private List<Transform> spawnPoints; // Lista de puntos de spawn
    [SerializeField] private int totalWaves = 3; // Cantidad total de waves a spawnear
    [SerializeField] private GameObject PlanetaConquistado;

    private int currentWave = 0;
    private float waveTimer = 0f;
    private bool spawning = false;

    private void Start()
    {
        StartCoroutine(StartFirstWaveAfterDelay());
    }

    private IEnumerator StartFirstWaveAfterDelay()
    {
        yield return new WaitForSeconds(5f); // Esperar 5 segundos antes de iniciar la primera oleada
        StartNextWave();
    }

    private IEnumerator SpawnearPlanetaConquistado()
    {   yield return new WaitForSeconds(25f); 
        GameObject planetaC = Instantiate(PlanetaConquistado,transform.parent);
        planetaC.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, 0);
        planetaC.transform.rotation = Quaternion.identity;
            coordenada.i++;

        Destroy(gameObject);
    }

    private void Update()
    {
        if (currentWave >= totalWaves)
        {
            StartCoroutine(SpawnearPlanetaConquistado());
        }

        if (!spawning)
        {
            waveTimer += Time.deltaTime;

            if (waveTimer >= timeBetweenWaves)
            {
                StartNextWave();
            }
        }
    }

    private void StartNextWave()
    {
        StartCoroutine(SpawnWave());
        currentWave++;
        waveTimer = 0f;
    }

    private IEnumerator SpawnWave()
    {
        spawning = true;

        for (int i = 0; i < waveSize; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0f); // Tiempo entre cada enemigo en la oleada
        }

        spawning = false;
    }

    private void SpawnEnemy()
    {
        if (spawnPoints.Count == 0)
        {
            Debug.LogError("No se han configurado puntos de spawn.");
            return;
        }

        int randomIndex = Random.Range(0, spawnPoints.Count);
        Transform spawnPoint = spawnPoints[randomIndex];
        GameObject enemy = Instantiate(enemyPrefab);
        enemy.transform.position = new Vector3(spawnPoint.position.x, spawnPoint.transform.position.y,0);
        enemy.transform.rotation = Quaternion.identity;

    }
}

