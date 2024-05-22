using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretBuilder : MonoBehaviour
{
    public turretBluePrint basicTurret;
    public turretBluePrint luancherTurret;

    public turretBluePrint CurretTurret;
    
    public void OnBasicSelect()
    {
        CurretTurret = basicTurret;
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