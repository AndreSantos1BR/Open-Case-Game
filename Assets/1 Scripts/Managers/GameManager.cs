using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;

[NoAutoStaticsCleanup]
public class GameManager : MonoBehaviour
{
    // modes
    public enum GameMode
    {
        MainMenu,
        Custom,
        Gameplay
    }

    public GameMode currentGameMode;

    // singleton
    public static GameManager Instance { get; private set; }

    // switch event
    public UnityEvent modeSwitchEvent;

    private void Awake()
    {
        // singleton
        if (Instance != null && Instance != this)
            Destroy(this);
        if (Instance == null)
            Instance = this;

        // start on main menu
        SwitchGameMode(GameMode.MainMenu);

        // switch event
        if (modeSwitchEvent == null)
            modeSwitchEvent = new UnityEvent();
    }

    public void SwitchGameMode(GameMode newMode)
    {
        currentGameMode = newMode;
        modeSwitchEvent.Invoke();
    }
}
