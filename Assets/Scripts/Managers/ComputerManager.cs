using System;
using TMPro;
using UnityEngine;

public class ComputerManager : MonoBehaviour
{
    [SerializeField] NavegationManager navManager;  

    public void ToggleFocus()
    {
        if (navManager.currentFocus == NavegationManager.Focus.ComputerMenu)
            Cursor.visible = false;
        else
            Cursor.visible = true;
    }

}
