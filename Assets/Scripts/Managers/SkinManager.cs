using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkinManager : MonoBehaviour
{
    public Button[] EquipButtons;
    //public TMP_Text[] EquipButtonTexts;

    public static SkinManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        ButtonStates();
    }

    public void ButtonStates()
    {
        int currentskinindex = SaveAndLoadData.saveData.currentSkin;

        foreach (Button button in EquipButtons)
        {
            Equip(button);
        }

        Unequip(currentskinindex);
    }

    void Equip(Button button)
    {
        button.interactable = true;
    }

    void Unequip(int currentskinindex)
    {
        EquipButtons[currentskinindex].interactable = false;
    }
}
