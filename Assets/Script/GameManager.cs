using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }

        instance = this;
    }

    public int gold = 100;
    public int life = 10;

    public TurretBuilder turretBuilder;
    public WaveController waveController;

    public TMP_Text GoldText;
    public TMP_Text LifeText;

    private void Start()
    {
        GoldText.text = "GOLD : " + gold;
        LifeText.text = "Life : " + life;
    }

    public void AddGold(int value)
    {
        gold += value;
        GoldText.text = "GOLD : " + gold;
    }

    public void UseGold(int value)
    {
        gold -= value;
        GoldText.text = "GOLD : " + gold;
    }

    public void Addlife(int value)
    {
        life += value;
        LifeText.text = "Life : " + life;
    }

    public void DecreaselLife(int value)
    {
        life -= value;
        LifeText.text = "Life : " + life;
    }
}
