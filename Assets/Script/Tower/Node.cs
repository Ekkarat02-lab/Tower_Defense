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
    private void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.GetColor("_BaseColor");
    }

    private void OnMouseEnter()
    {
        if (rend != null)
        {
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
            //TODO Show PopUp Cannot build here
            Debug.Log("Can't Build turret here!");
            return;
        }
        else
        {
            if (TurretBuilder.instance.CurretTurret == null)
            {
                Debug.Log("No Turret to build now!");
                return;
            }

            Turret = Instantiate(TurretBuilder.instance.CurretTurret, transform);
            Turret.transform.localPosition = Vector3.zero;
            Turret.transform.localScale = new Vector3(1, 20, 1);

            TurretBuilder.instance.CurretTurret = null;

        } 
    }
}