using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Node : MonoBehaviour
{
    public GameObject Turret;
    
    private Renderer  rend;
    private Color originalColor;
    public Color hoverColor;
    public Color CantBuildColor;
    private void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.GetColor("_BaseColor");
    }

    private void OnMouseEnter()
    {
        if (rend != null)
        {
            if (GameManager.instance.turretBuilder.CurretTurret != null)
            {
                if (GameManager.instance.turretBuilder.CurretTurret.price > GameManager.instance.gold)
                {
                    rend.material.SetColor("_BaseColor", CantBuildColor);
                    return;
                }
            }
            rend.material.SetColor("_BaseColor", hoverColor);
        }
    }

    private void OnMouseExit()
    {
        if (rend != null)
        {
            rend.material.SetColor("_BaseColor", originalColor);
        }
    }

    private void OnMouseDown()
    {
        if (Turret != null)
        {
            Debug.Log("Can't Build turret here!");
            return;
        }
        else
        {
            if (GameManager.instance.turretBuilder.CurretTurret == null)
            {
                Debug.Log("No Turret to build now!");
            }
            else
            {
                if (GameManager.instance.turretBuilder.CurretTurret.price > GameManager.instance.gold)
                {
                    Debug.Log("Move Gold require to build!");
                }
                else
                {
                    GameManager.instance.UseGold(GameManager.instance.turretBuilder.CurretTurret.price);
                    Turret = Instantiate(GameManager.instance.turretBuilder.CurretTurret.prefab, transform);
                    Turret.transform.localPosition = Vector3.zero;
                    Turret.transform.localScale = new Vector3(1, 20, 1);
                }
            }

            GameManager.instance.turretBuilder.CurretTurret = null;

        } 
    }
}