using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BaseEnemy : MonoBehaviour
{
    public float maxHp = 100f;
    private float hp;
    public Image HpBar;
    
    public float WalkSpeed = 3f; // ความเร็วในการเดิน
    
    public Transform[] waypoints; // จุดที่ต้องผ่าน
    
    public int currentWaypointIndex = 0; // ดัชนีของจุดที่เดินถึงแล้ว

    public int goldDrop = 25;

    public void SetupEnemy(Transform[] waypointInput)
    {
        waypoints = waypointInput;
        hp = maxHp;
    }

    // Update is called once per frame
    void Update()
    {
        // ตรวจสอบว่ามาถึงจุดสุดท้ายแล้วหรือไม่
        if (currentWaypointIndex + 1 == waypoints.Length)
        {
            GameManager.instance.DecreaselLife(1);
            //TODO - enemy in scene count
            
            Destroy(gameObject); // ทำลายเกมอ็อบเจกต์
            return;
        }
        
        // คำนวณทิศทางการเคลื่อนที่ไปยังจุดต่อไป
        Vector3 moveDirection = waypoints[currentWaypointIndex + 1].position - transform.position;

        // ตรวจสอบว่าระยะทางถึงจุดปลายทางน้อยกว่าหรือเท่ากับระยะที่จะเคลื่อนที่ในเฟรมนี้หรือไม่
        if (moveDirection.magnitude <= WalkSpeed * Time.deltaTime)
        {
            currentWaypointIndex++; // เลื่อนดัชนีจุดที่เดินถึงแล้ว
            transform.position = waypoints[currentWaypointIndex].position; // ย้ายไปยังจุดถัดไป
        }
        
        // เคลื่อนที่ตัวเองไปในทิศทางที่กำหนดด้วยความเร็วและเวลาเฟรม
        transform.Translate(moveDirection.normalized * WalkSpeed * Time.deltaTime, Space.World);
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;
        HpBar.fillAmount = hp / maxHp;
        if (hp < 0)
        {
            GameManager.instance.AddGold(goldDrop);
            //TODO - enemy in scene count
            
            Destroy(gameObject); // ทำลายเกมอ็อบเจกต์
            return;
        }
    }
}