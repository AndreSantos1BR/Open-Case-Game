using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ClockMenuHandler : MonoBehaviour
{
    [Header("The menu")]
    [SerializeField] CanvasGroup menuGroup;
    Button thisButton;
    bool MenuIsOpen;

    // clock
    [SerializeField] TextMeshProUGUI clock;
    public bool Use24HourClock;
    public bool useCaseTimer;

    [SerializeField] Toggle realtimeToggle;
    [SerializeField] Toggle twentyFouHourClockToggle;
    [SerializeField] Toggle caseTimerClockToggle;

    // PlayerPrefs keys
    const string KeyUseCaseTimer = "Clock_UseCaseTimer";
    const string KeyUse24Hour = "Clock_Use24Hour";

    // case timer
    float caseTime;
    bool timerStopped;

    private void Start()
    {
        // get mode from PlayerPrefs
        useCaseTimer = PlayerPrefs.GetInt(KeyUseCaseTimer, 0) == 1;
        Use24HourClock = PlayerPrefs.GetInt(KeyUse24Hour, 1) == 1;

        // set toggles without triggering the listeners
        realtimeToggle.SetIsOnWithoutNotify(!useCaseTimer);
        caseTimerClockToggle.SetIsOnWithoutNotify(useCaseTimer);
        twentyFouHourClockToggle.SetIsOnWithoutNotify(Use24HourClock);

        // add listeners to the toggles
        realtimeToggle.onValueChanged.AddListener(OnRealtimeToggleChanged);
        caseTimerClockToggle.onValueChanged.AddListener(OnCaseTimerToggleChanged);
        twentyFouHourClockToggle.onValueChanged.AddListener(On24HourToggleChanged);

        // menu starts closed
        thisButton = GetComponent<Button>();
        SetMenuOpen(false);

        if (thisButton)
            thisButton.onClick.AddListener(ToggleMenu);
    }

    private void OnDestroy()
    {
        realtimeToggle.onValueChanged.RemoveListener(OnRealtimeToggleChanged);
        caseTimerClockToggle.onValueChanged.RemoveListener(OnCaseTimerToggleChanged);
        twentyFouHourClockToggle.onValueChanged.RemoveListener(On24HourToggleChanged);

        if (thisButton)
            thisButton.onClick.RemoveListener(ToggleMenu);
    }

    // menu
    public void ToggleMenu()
    {
        SetMenuOpen(!MenuIsOpen);
    }

    void SetMenuOpen(bool open)
    {
        MenuIsOpen = open;
        menuGroup.alpha = open ? 1f : 0f;
        menuGroup.interactable = open;
        menuGroup.blocksRaycasts = open;
    }

    // true if the pointer is over this object or the menu
    bool IsPointerOverMenuOrButton()
    {
        if (EventSystem.current == null || Mouse.current == null)
            return false;

        PointerEventData data = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };

        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);

        foreach (var r in results)
        {
            if (r.gameObject.transform.IsChildOf(menuGroup.transform) ||
                r.gameObject.transform.IsChildOf(transform))
                return true;
        }

        return false;
    }

    private void Update()
    {
        // click outside closes the menu
        if (MenuIsOpen && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !IsPointerOverMenuOrButton())
            SetMenuOpen(false);

        if (!useCaseTimer)
            UpdateTime();

        if (useCaseTimer && GameManager.Instance.currentGameMode != GameManager.GameMode.Gameplay)
            UpdateTime();

        if (useCaseTimer && GameManager.Instance.currentGameMode == GameManager.GameMode.Gameplay)
            UpdateCaseTimer();
    }

    void UpdateTime()
    {
        DateTime now = DateTime.Now;

        if (Use24HourClock)
            clock.text = now.ToString("HH:mm");
        else
            clock.text = now.ToString("hh:mm tt");
    }

    // counting time and updating clock.text
    void UpdateCaseTimer()
    {
        if (!timerStopped)
            caseTime += Time.deltaTime;

        TimeSpan t = TimeSpan.FromSeconds(caseTime);

        if (t.TotalHours >= 1)
            clock.text = t.ToString(@"hh\:mm\:ss");
        else
            clock.text = t.ToString(@"mm\:ss");
    }

    // stop the clock public function
    public void StopClock()
    {
        timerStopped = true;
    }

    // resume / reset the case timer
    public void ResumeClock()
    {
        timerStopped = false;
    }

    public void ResetCaseTimer()
    {
        caseTime = 0f;
        timerStopped = false;
    }

    // functions to be called from toggles to change the bools Use24HourClock and useCaseTimer
    void OnRealtimeToggleChanged(bool isOn)
    {
        if (isOn)
        {
            SetCaseTimerMode(false);
        }
        else if (!caseTimerClockToggle.isOn)
        {
            // can't have both off
            realtimeToggle.SetIsOnWithoutNotify(true);
        }
    }

    void OnCaseTimerToggleChanged(bool isOn)
    {
        if (isOn)
        {
            SetCaseTimerMode(true);
        }
        else if (!realtimeToggle.isOn)
        {
            // can't have both off
            caseTimerClockToggle.SetIsOnWithoutNotify(true);
        }
    }

    void SetCaseTimerMode(bool value)
    {
        useCaseTimer = value;

        // keep them opposite
        realtimeToggle.SetIsOnWithoutNotify(!value);
        caseTimerClockToggle.SetIsOnWithoutNotify(value);

        PlayerPrefs.SetInt(KeyUseCaseTimer, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    void On24HourToggleChanged(bool isOn)
    {
        Use24HourClock = isOn;

        PlayerPrefs.SetInt(KeyUse24Hour, isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
}