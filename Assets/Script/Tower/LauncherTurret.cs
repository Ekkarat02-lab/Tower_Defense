using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class LauncherTurret : BaseTurret
{

    public float damage = 10f;

    public float bombRange = 3f;
    
    public GameObject missilePrefab;

    public Transform muzzle;

    public float fireRate = 0.5f;

    private float fireTimer;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();

        if (fireTimer <= 0f)
        {
            if(target == null)
                return;
            Fire();
            fireTimer = 1f / fireRate;
        }
        else
        {
            fireTimer -= Time.deltaTime;
        }
    }

    public void Fire()
    {
        GameObject missileGo = Instantiate(missilePrefab, muzzle.position, muzzle.rotation);

        Missile missile = missileGo.GetComponent<Missile>();

        if (missile != null)
        {
            missile.SetUpMissile(target.transform, damage,bombRange);
        }


    }
}
