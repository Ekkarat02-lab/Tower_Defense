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
    
    public float WalkSpeed = 3f;
    
    public Transform[] waypoints;
    
    public int currentWaypointIndex = 0;

    public int goldDrop = 25;

    private bool isDie = false;

    public void SetupEnemy(Transform[] waypointInput)
    {
        GameManager.instance.waveController.allEnemiesInScene++;
        
        waypoints = waypointInput;
        hp = maxHp;
    }

    void Update()
    {
        if (GameManager.instance.isGameEnd)
        {
            Destroy(gameObject);
            return;
        }
        if (currentWaypointIndex + 1 == waypoints.Length)
        {
            if (!isDie)
            {
                GameManager.instance.DecreaselLife(1);
                GameManager.instance.waveController.allEnemiesInScene--;
            
                Destroy(gameObject);
                isDie = true;
                return;
            }
        }
        Vector3 moveDirection = waypoints[currentWaypointIndex + 1].position - transform.position;

        if (moveDirection.magnitude <= WalkSpeed * Time.deltaTime)
        {
            currentWaypointIndex++;
            transform.position = waypoints[currentWaypointIndex].position;
        }

        transform.Translate(moveDirection.normalized * WalkSpeed * Time.deltaTime, Space.World);
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;
        HpBar.fillAmount = hp / maxHp;
        if (hp < 0)
        {
            if (!isDie)
            {
                GameManager.instance.AddGold(goldDrop);
                GameManager.instance.waveController.allEnemiesInScene--;
                Destroy(gameObject);
                return;
            }
        }
    }
}