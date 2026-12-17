using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class NavegationManager : MonoBehaviour
{   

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

    // focus switch event
    public UnityEvent OnFocusSwitch;

    private void Start()
    {
        OnModeSwitch();
    }

    public void OnModeSwitch()
    {

        Debug.Log("Game mode changed to " + GameManager.Instance.currentGameMode.ToString());

        if (GameManager.Instance.currentGameMode == GameManager.GameMode.MainMenu)
        {
            SwitchFocus(Focus.ComputerMenu);
            foreach (Button b in buttons)
            {
                b.interactable = false;
            }
        }

        if (GameManager.Instance.currentGameMode == GameManager.GameMode.Custom)
        {
            SwitchFocus(Focus.OpenShot);
            foreach (Button b in buttons)
            {
                b.interactable = false;
            }
        }

        if (GameManager.Instance.currentGameMode == GameManager.GameMode.Gameplay)
        {
            SwitchFocus(Focus.OpenShot);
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

        OnFocusSwitch.Invoke();
    }

    private void SetGroupVisible(CanvasGroup group, bool visible)
    {
        if (group == null) return;

        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
    }   

}