using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class BaseTurret : MonoBehaviour
{
    public int sellprice;
    public int upgradeprice;
    public GameObject upgradePrefab;
    
    [SerializeField] public GameObject target;

    public float range = 10f;

    public Transform pathToRotate;

    private GameObject[] allEnemies;

    private float minDistance = float.MaxValue;
    private GameObject nearestEnemy;

    private float timer = 0.25f;

    void Start()
    {
        
    }

    public virtual void Update()
    {
        if (GameManager.instance.isGameEnd)
        {
            target = null;
            return;
        }
        if (timer <= 0)
        {
            allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
            minDistance = float.MaxValue;
            nearestEnemy = null;
            for (int i = 0; i < allEnemies.Length; i++)
            {
                float distance = Vector3.Distance(transform.position, allEnemies[i].transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestEnemy = allEnemies[i];
                }
            }

            if (minDistance < range)
            {
                target = nearestEnemy;
            }
            else
            {
                target = null;
            }
            
            timer = 0.25f;
        }
        else
        {
            timer -= Time.deltaTime;
        }

        if (target != null)
        {
            Vector3 lookDirection = target.transform.position - transform.position;
            lookDirection.y = 0f;
            pathToRotate.rotation = Quaternion.LookRotation(lookDirection);
        }
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}