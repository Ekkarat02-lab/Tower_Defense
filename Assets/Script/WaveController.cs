using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    public bool isWavwEnd = false;
    
    public GameObject[] enemiesWavePrefab;//Odject Game
    public int[] enemiesWaveCount;//specified amount
    public float[] enemiesDelay;
    public float[] waveDelay;

    public int currentWaveIndex = 0;

    public float timer = 0f;

    public int currentEnemiesCount = 0;

    public Transform[] waypoints;
    
    // Start is called before the first frame update
    void Start()
    {
        timer = 3f;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentWaveIndex == enemiesWavePrefab.Length)
        {
            isWavwEnd = true;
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
