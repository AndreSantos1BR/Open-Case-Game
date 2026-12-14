using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProgramIcon : MonoBehaviour
{
    [SerializeField] Program thisProgram;
    [SerializeField] GameObject WindowPrefab;
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] Image iconImage;
    [SerializeField] RectTransform areaForWindows;
    [SerializeField] RectTransform taskBarButtonSpace;
    [SerializeField] float doubleClickTime = 0.4f;
    Button iconButton;


    // time of the last click
    float lastClickTime = -1f;

    private void Start()
    {
        // button
        iconButton = GetComponent<Button>();
        if (iconButton)
            iconButton.onClick.AddListener(OnIconClick);

        // info/ ID
        if (thisProgram != null)
        {
            iconImage.sprite = thisProgram.programIcon;
            // updates on locale Change
            thisProgram.programName.StringChanged += UpdateTitle;
        }
    }

    private void OnDestroy()
    {
        if (iconButton)
            iconButton.onClick.RemoveListener(OnIconClick);

        if (thisProgram != null)
            thisProgram.programName.StringChanged -= UpdateTitle;
    }

    void UpdateTitle(string value) // update on Locale Change
    {
        if (titleText)
            titleText.text = value;
    }

    // needs 2 clicks in a row to open
    void OnIconClick()
    {
        if (lastClickTime >= 0f && Time.unscaledTime - lastClickTime <= doubleClickTime)
        {
            lastClickTime = -1f;
            OpenProgram();
        }
        else
        {
            lastClickTime = Time.unscaledTime;
        }
    }

    void OpenProgram()
    {

        // check the taskbar for a button of the same program
        if (taskBarButtonSpace)
        {
            foreach (TaskBarButton tb in taskBarButtonSpace.GetComponentsInChildren<TaskBarButton>())
            {
                if (tb.Window != null && tb.Program != null && tb.Program.IsSameAs(thisProgram))
                {
                    // already open: make it visible or bring to front
                    if (tb.Window.IsMinimized)
                        tb.Window.RestoreUp();
                    else
                        tb.Window.transform.SetAsLastSibling();

                    return;
                }
            }
        }


        if (WindowPrefab)
        {
            GameObject window = Instantiate(WindowPrefab, areaForWindows);
            WindowBehavior wBehavior = window.GetComponent<WindowBehavior>();

            if (wBehavior)
                wBehavior.FillWindowInfo(thisProgram, taskBarButtonSpace);
        }
    }
}