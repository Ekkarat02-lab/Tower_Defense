using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NodeUI : MonoBehaviour
{
    public GameObject canvesGO;
    public TMP_Text sellText;
    public TMP_Text upgradeText;
    public Button upgradeBTN;
    public Node currentNode;

    public void ShowNodeUI(Node node)
    {
        if(GameManager.instance.isGameEnd)
            return;
        currentNode = node;
        if(currentNode.myTurret == null)
            return;

        transform.position = currentNode.transform.position;
        BaseTurret tempTurret = currentNode.myTurret;

        sellText.text = "SELL\n" + tempTurret.sellprice;
        if (tempTurret.upgradePrefab == null)
        {
            upgradeBTN.interactable = false;
            upgradeText.text = "UPGRADE\n0";
        }
        else
        {
            upgradeBTN.interactable = true;
            upgradeText.text = "UPGRADE\n" + tempTurret.upgradeprice;
        }
        canvesGO.SetActive(true);
    }

    public void HideNodeUI()
    {
        currentNode = null;
        canvesGO.SetActive(false);
    }

    public void OnSellBtnClick()
    {
        if(currentNode == null)
            return;
        currentNode.OnSellTurret();
        HideNodeUI();
    }

    public void OnUpgradeBtnClick()
    {
        if(currentNode == null)
            return;
        currentNode.OnUpgradeTurret();
        HideNodeUI();
    }

    private void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            RaycastHit hitInfo;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hitInfo, float.MaxValue))
            {
                Node tempNode = hitInfo.collider.gameObject.GetComponent<Node>();
                if (tempNode == null)
                {
                    HideNodeUI();
                }
            }
            else
            {
                HideNodeUI();
            }
        }
    }
}