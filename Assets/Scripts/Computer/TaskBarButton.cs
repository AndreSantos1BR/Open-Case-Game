using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskBarButton : MonoBehaviour
{
    [SerializeField] Image programIcon;
    [SerializeField] TextMeshProUGUI titleText;

    [Header("Active/ Unactive")]
    [SerializeField] Sprite activeSprite;
    [SerializeField] Sprite unactiveSprite;
    Image buttonImage;

    Button button;
    Program thisProgram;
    WindowBehavior fatherWindow;

    public Program Program => thisProgram;
    public WindowBehavior Window => fatherWindow;

    private void OnEnable()
    {
        buttonImage = GetComponent<Image>();
    }

    private void OnDestroy()
    {
        if (button)
            button.onClick.RemoveListener(ToggleWindow);
    }

    private void Update()
    {
        if (fatherWindow.IsMinimized && unactiveSprite)
            buttonImage.sprite = unactiveSprite;
        else if (!fatherWindow.IsMinimized && activeSprite)
            buttonImage.sprite = activeSprite;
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

    void ToggleWindow()
    {
        if (!fatherWindow) return;

        if (fatherWindow.IsMinimized)
            fatherWindow.RestoreUp();
        else
            fatherWindow.Minimize();
    }
}