using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Node : MonoBehaviour
{
    public BaseTurret myTurret;
    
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
        if(GameManager.instance.isGameEnd)
            return;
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
        if (myTurret != null)
        {
            GameManager.instance.nodeUI.ShowNodeUI(this);
            return;
        }
        else
        {
            GameManager.instance.nodeUI.HideNodeUI();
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
                    myTurret = Instantiate(GameManager.instance.turretBuilder.CurretTurret.prefab, transform).GetComponent<BaseTurret>();
                    myTurret.transform.localPosition = Vector3.zero;
                    myTurret.transform.localScale = new Vector3(1, 20, 1);
                }
            }
            GameManager.instance.turretBuilder.CurretTurret = null;
        } 
    }

    public void OnSellTurret()
    {
        if(myTurret == null)
            return;
        GameManager.instance.AddGold(myTurret.sellprice);
        Destroy(myTurret.gameObject);
        myTurret = null;
    }

    public void OnUpgradeTurret()
    {
        if(myTurret == null || myTurret.upgradePrefab == null)
            return;
        if (GameManager.instance.gold < myTurret.upgradeprice)
        {
            Debug.Log("Move Gold require to Upgrade!");
            return;
        }
        GameManager.instance.UseGold(myTurret.upgradeprice);
        BaseTurret tempTurret = myTurret;
        myTurret = Instantiate(myTurret.upgradePrefab, transform).GetComponent<BaseTurret>();
        myTurret.transform.localPosition = Vector3.zero;
        myTurret.transform.localScale = new Vector3(1, 20, 1);
        Destroy(tempTurret.gameObject);
    }
}