using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    public bool isWaveEnd = false;
    public int allEnemiesInScene = 0;
    
    public GameObject[] enemiesWavePrefab;
    
    [Header("amount enemies")]
    public int[] enemiesWaveCount;

    [Header("Time in Building Enemies")]
    public float[] enemiesDelay;

    [Header("Wait in time create new enemies")]
    public float[] waveDelay;
    
    public int currentWaveIndex = 0;
    
    public float timer = 0f;
    public int currentEnemiesCount = 0;
    
    public Transform[] waypoints;

    void Start()
    {
        timer = 3f;
    }

    void Update()
    {
        if (GameManager.instance.isGameEnd)
        {
            return;
        }
        if (isWaveEnd && allEnemiesInScene <= 0)
        {
            GameManager.instance.ShowWinUI();
        }
        if (currentWaveIndex == enemiesWavePrefab.Length)
        {
            isWaveEnd = true;
            return;
        }
        
        if (timer <= 0)
        {
            GameObject enemyObj = Instantiate(enemiesWavePrefab[currentWaveIndex], waypoints[0].position, transform.rotation);
            BaseEnemy be = enemyObj.GetComponent<BaseEnemy>();
            if (be != null)
            {
                be.SetupEnemy(waypoints);
            }
            else
            {
                Destroy(enemyObj);
            }
            currentEnemiesCount++;
            timer = enemiesDelay[currentWaveIndex];

            if (currentEnemiesCount == enemiesWaveCount[currentWaveIndex])
            {
                currentEnemiesCount = 0;
                timer = waveDelay[currentWaveIndex];
                currentWaveIndex++;
            }
        }
        else
        {
            timer -= Time.deltaTime;
        }
    }
}