using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicTurret : BaseTurret
{
    public float damage = 10f;
    
    public GameObject bulletPrefab;
    public Transform[] muzzles;
    private int muzzleIndex = 0;
    
    public float fireRate = 2f;
    private float firetimer;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        
        if (firetimer <= 0)
        {
            if (target == null)
                return;
            Fire();
            firetimer = 1f / fireRate;
        }
        else
        {
            firetimer -= Time.deltaTime;
        }
    }

    public void Fire()
    {
        Debug.Log("Fire");
        GameObject bulletGo = Instantiate(bulletPrefab, muzzles[muzzleIndex].position, muzzles[muzzleIndex].rotation);
        Bullet bullet = bulletGo.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetUpBullet(target.transform, damage);
        }
        muzzleIndex++;
        if (muzzleIndex >= muzzles.Length)
        {
            muzzleIndex = 0;
        }
    }
}
