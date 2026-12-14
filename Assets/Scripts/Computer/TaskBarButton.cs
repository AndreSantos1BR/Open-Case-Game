using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskBarButton : MonoBehaviour
{
    [SerializeField] Image programIcon;
    [SerializeField] TextMeshProUGUI titleText;

    Button button;
    Program thisProgram;
    WindowBehavior fatherWindow;

    private void OnDestroy()
    {
        if (button)
            button.onClick.RemoveListener(ToggleWindow);
    }

    public void FillTaskBarInfo(Program program, WindowBehavior wBehavior)
    {
        thisProgram = program;
        fatherWindow = wBehavior;

        button = GetComponent<Button>();
        if (button)
            button.onClick.AddListener(ToggleWindow);

        if (programIcon) programIcon.sprite = thisProgram.programIcon;
        if (titleText) titleText.text = thisProgram.programName.GetLocalizedString();
    }

    // visible -> minimize, minimized -> show again (size is not touched)
    void ToggleWindow()
    {
        if (!fatherWindow) return;

        if (fatherWindow.IsMinimized)
            fatherWindow.RestoreUp();
        else
            fatherWindow.Minimize();
    }
}