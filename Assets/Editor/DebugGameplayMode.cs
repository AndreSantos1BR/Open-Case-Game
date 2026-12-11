using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GameManager))]
public class DebugGameplayMode : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GameManager gameManager = (GameManager)target;

        GUILayout.Space(8);
        if (GUILayout.Button("Change Mode to Gameplay(Debug)"))
            gameManager.SwitchGameMode(GameManager.GameMode.Gameplay);
    }
}
