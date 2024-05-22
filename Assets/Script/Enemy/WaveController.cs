using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    public bool isWaveEnd = false; // สถานะของการทำงานของคลาส WaveController

    // อ็อบเจกต์ของศัตรูที่จะสร้างในคลื่นแต่ละครั้ง
    public GameObject[] enemiesWavePrefab;

    // จำนวนศัตรูในแต่ละครั้ง
    [Header("amount enemies")]
    public int[] enemiesWaveCount;

    [Header("Time in Building Enemies")]
    public float[] enemiesDelay;

    [Header("Wait in time create new enemies")]
    public float[] waveDelay;

    // ดัชนีของคลื่นปัจจุบัน
    public int currentWaveIndex = 0;

    // ตัวนับเวลา
    public float timer = 0f;

    // จำนวนศัตรูปัจจุบันที่มีอยู่ในฉาก
    public int currentEnemiesCount = 0;

    // จุดที่ศัตรูจะเดินไป
    public Transform[] waypoints;

    // Start is called before the first frame update
    void Start()
    {
        // ตั้งค่าเริ่มต้นของตัวนับเวลา
        timer = 3f;
    }

    // Update is called once per frame
    void Update()
    {
        // ตรวจสอบว่าเราอยู่ในคลื่นสุดท้ายหรือไม่
        if (currentWaveIndex == enemiesWavePrefab.Length)
        {
            isWaveEnd = true; // ตั้งค่าว่าคลื่นสิ้นสุดแล้ว
            return;
        }

        // ตรวจสอบเวลาที่เหลือ
        if (timer <= 0)
        {
            // สร้างศัตรู
            GameObject enemyObj = Instantiate(enemiesWavePrefab[currentWaveIndex], waypoints[0].position, transform.rotation);
            BaseEnemy be = enemyObj.GetComponent<BaseEnemy>(); // หาคลาส BaseEnemy ในศัตรูที่สร้างขึ้น
            if (be != null)
            {
                be.SetupEnemy(waypoints); // ตั้งค่าจุดเดินทางให้กับศัตรู
            }
            else
            {
                Destroy(enemyObj); // ทำลายศัตรูหากไม่พบคลาส BaseEnemy
            }
            currentEnemiesCount++; // เพิ่มจำนวนศัตรูที่มีในฉาก
            timer = enemiesDelay[currentWaveIndex]; // ตั้งเวลารอถัดไป

            // ตรวจสอบว่าศัตรูในคลื่นปัจจุบันทุกตัวถูกสร้างแล้วหรือไม่
            if (currentEnemiesCount == enemiesWaveCount[currentWaveIndex])
            {
                currentEnemiesCount = 0; // รีเซ็ตจำนวนศัตรูในคลื่นปัจจุบัน
                timer = waveDelay[currentWaveIndex]; // ตั้งเวลารอถัดไป
                currentWaveIndex++; // เลื่อนไปยังคลื่นถัดไป
            }
        }
        else
        {
            timer -= Time.deltaTime; // ลดเวลาตามเฟรม
        }
    }
}
