using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretBuilder : MonoBehaviour
{
    public turretBluePrint basicTurret;
    public turretBluePrint basic2Turret;
    public turretBluePrint luancherTurret;

    public turretBluePrint CurretTurret;
    
    public void OnBasicSelect()
    {
        CurretTurret = basicTurret;
    }

    public void OnBasic2Selecl()
    {
        CurretTurret = basic2Turret;
    }
    
    public void OnLuancherSelecl()
    {
        CurretTurret = luancherTurret;
    }
}
[System.Serializable]
public class turretBluePrint
{
    public GameObject prefab;
    public int price;
}
