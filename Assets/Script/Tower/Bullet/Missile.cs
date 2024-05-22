using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    private Transform target;
    private float damage;
    private float bombRange = 3f;

    public float moveSpeed = 15f;
    
    // Start is called before the first frame update
    public void SetUpMissile(Transform TargetInput, float DamageInput, float BombRamgeInput)
    {
        target = TargetInput;
        damage = DamageInput;
        bombRange = BombRamgeInput;
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 movedirection = target.position - transform.position;

        if (movedirection.magnitude < moveSpeed * Time.deltaTime)
        {
            Collider[] allobjectinRange = Physics.OverlapSphere(target.position, bombRange);
            for (int i = 0; i < allobjectinRange.Length; i++)
            {
                BaseEnemy be = allobjectinRange[i].GetComponent<BaseEnemy>();
                if (be != null)
                {
                    be.TakeDamage(damage);
                }
            }
            Destroy(gameObject);
            return;
        }
        
        transform.Translate(movedirection.normalized * moveSpeed * Time.deltaTime, Space.World);
    }
}
