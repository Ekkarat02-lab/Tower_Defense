using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public Button[] levelBtn;

    public GameObject levelSelectUI;
    public GameObject ConfirmExitUI;

    private int levelPass;

    public bool isResetSave;
    
    private void Start()
    {
        if (isResetSave)
        {
            PlayerPrefs.DeleteAll();
            
        }
        
        if (PlayerPrefs.HasKey("LEVELPASS"))
        {
            levelPass = PlayerPrefs.GetInt("LEVELPASS"); //Value in LEVELPASS => 0,1,2,3
        }
        else
        {
            levelPass = 0;
            PlayerPrefs.SetInt("LEVELPASS" ,0);
        }
    }

    public void ShowLevelSelect()
    {
        for (int i = 0; i < levelBtn.Length; i++)
        {
            if (i <= levelPass)
            {
                levelBtn[i].interactable = true;
            }
            else
            {
                levelBtn[i].interactable = false;
            }
        }
        levelSelectUI.SetActive(true);
    }

    public void HideLevelSelect()
    {
        levelSelectUI.SetActive(false);
    }

    public void ShowConfirmExit()
    {
        ConfirmExitUI.SetActive(true);
    }

    public void HideConfirmExit()
    {
        ConfirmExitUI.SetActive(false);
    }

    public void OnExitBtnClick()
    {
        Application.Quit();
    }

    public void OnLevelClick(int levelInt)
    {
        SceneManager.LoadScene(levelInt);
    }
}
