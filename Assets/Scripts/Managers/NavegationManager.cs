using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NavegationManager : MonoBehaviour
{
    // modes
    enum NavegationMode
    {
        MainMenu,
        Custom,
        Gameplay
    }

    NavegationMode currentNavMode;

    // menus
    [HideInInspector]
    public enum Focus
    {
        OpenShot,
        ComputerMenu,
        VoiceRecorderMenu,
        PhoneMenu,
        FileBoxMenu,
        TvMenu,
        SoundSystemMenu,
        PinBoardMenu
    }
    [HideInInspector]
    public Focus currentFocus;

    public CanvasGroup computerGroup;
    public CanvasGroup voiceRecorderGroup;
    public CanvasGroup phoneGroup;
    public CanvasGroup fileboxGroup;
    public CanvasGroup tvGroup;
    public CanvasGroup soundSystemGroup;
    public CanvasGroup pinboardGroup;

    // buttons
    public List<Button> buttons = new List<Button>();

    private void Awake()
    {
        GameManager.Instance.modeSwitchEvent.AddListener(OnModeSwitch);
    }

    public void OnModeSwitch()
    {
        string mode = GameManager.Instance.currentGameMode.ToString();

        if (Enum.TryParse(mode, out NavegationMode result))
        {
            currentNavMode = result;
        }
        else
        {
            Debug.LogWarning($"Modo '{mode}' não existe em NavegationMode.");
        }

        // the navegation
       
        if (currentNavMode == NavegationMode.MainMenu)
        {
            SwitchFocus(Focus.ComputerMenu);
            foreach (Button b in buttons)
            {
                b.interactable = false;
            }
        }

        if (currentNavMode == NavegationMode.Custom)
        {
            SwitchFocus(Focus.OpenShot);
            foreach (Button b in buttons)
            {
                b.interactable = false;
            }
        }

        if (currentNavMode == NavegationMode.Gameplay)
        {
            foreach (Button b in buttons)
            {
                b.interactable = true;
            }
        }
    }

    public void SwitchFocus(Focus newFocus)
    {
        currentFocus = newFocus;

        // right CanvasGroup alpha 1, all others 0
        // if OpenShot, all 0
        SetGroupVisible(computerGroup, newFocus == Focus.ComputerMenu);
        SetGroupVisible(voiceRecorderGroup, newFocus == Focus.VoiceRecorderMenu);
        SetGroupVisible(phoneGroup, newFocus == Focus.PhoneMenu);
        SetGroupVisible(fileboxGroup, newFocus == Focus.FileBoxMenu);
        SetGroupVisible(tvGroup, newFocus == Focus.TvMenu);
        SetGroupVisible(soundSystemGroup, newFocus == Focus.SoundSystemMenu);
        SetGroupVisible(pinboardGroup, newFocus == Focus.PinBoardMenu);
    }

    private void SetGroupVisible(CanvasGroup group, bool visible)
    {
        if (group == null) return;

        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
    }   

}