using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretBuilder : MonoBehaviour
{
    public static TurretBuilder instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }

        instance = this;
    }

    public GameObject basicTurret;
    public GameObject basic2Turret;

    public GameObject CurretTurret;

    private void Start()
    {
        
    }

    public void OnBasicSelect()
    {
        CurretTurret = basicTurret;
    }

    public void OnBasic2Selecl()
    {
        CurretTurret = basic2Turret;
    }
}
