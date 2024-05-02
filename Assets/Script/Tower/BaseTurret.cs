using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class BaseTurret : MonoBehaviour
{
    [SerializeField] public GameObject target; // อ็อบเจกต์ที่เป็นเป้าหมายของปืน

    public float range = 10f; // ระยะที่ปืนสามารถมองเห็นได้

    public Transform pathToRotate; // เส้นทางที่ปืนจะหมุนไปยังเพื่อต่อเส้นทางของการยิง

    private GameObject[] allEnemies; // อาร์เรย์ของศัตรูทั้งหมดในฉาก

    private float minDistance = float.MaxValue; // ระยะทางที่สั้นที่สุดจากปืนไปยังศัตรู

    private GameObject nearestEnemy; // ศัตรูที่อยู่ใกล้ที่สุดกับปืน

    private float timer = 0.25f; // ตัวนับเวลาเพื่อควบคุมความถี่ในการตรวจสอบศัตรู

    // Start is called before the first frame update
    void Start()
    {
        // ไม่มีการดำเนินการที่ต้องทำเมื่อเริ่มต้นเกม
    }

    // Update is called once per frame
    public virtual void Update()
    {
        if (timer <= 0)
        {
            // ค้นหาศัตรูทั้งหมดในฉาก
            allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
            minDistance = float.MaxValue;
            nearestEnemy = null;
            for (int i = 0; i < allEnemies.Length; i++)
            {
                // คำนวณระยะทางระหว่างปืนกับศัตรูแต่ละตัว
                float distance = Vector3.Distance(transform.position, allEnemies[i].transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestEnemy = allEnemies[i];
                }
            }

            // ถ้าศัตรูที่อยู่ใกล้ที่สุดอยู่ในระยะที่ปืนสามารถมองเห็นได้
            if (minDistance < range)
            {
                target = nearestEnemy; // ตั้งเป้าหมายเป็นศัตรูที่อยู่ใกล้ที่สุด
            }
            else
            {
                target = null; // ไม่มีเป้าหมาย
            }
            
            timer = 0.25f; // รีเซ็ตตัวนับเวลา
        }
        else
        {
            timer -= Time.deltaTime; // ลดเวลาตามเฟรม
        }

        // หมุนปืนให้กลับไปที่เป้าหมาย
        if (target != null)
        {
            Vector3 lookDirection = target.transform.position - transform.position;
            lookDirection.y = 0f;
            pathToRotate.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    // แสดงเครื่องมือช่วยในการวาดเส้นรอบๆ ปืนเพื่อแสดงระยะที่ปืนสามารถมองเห็นได้
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
