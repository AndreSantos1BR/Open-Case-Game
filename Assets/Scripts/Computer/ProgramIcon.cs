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
    Button iconButton;

    private void Start()
    {
        // button
        iconButton = GetComponent<Button>();
        if (iconButton)
            iconButton.onClick.AddListener(OpenProgram);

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
            iconButton.onClick.RemoveListener(OpenProgram);

        if (thisProgram != null)
            thisProgram.programName.StringChanged -= UpdateTitle;
    }

    void UpdateTitle(string value) // update on Locale Change
    {
        if (titleText)
            titleText.text = value;
    }

    void OpenProgram()
    {
        if (WindowPrefab)
        {
            GameObject window = Instantiate(WindowPrefab, areaForWindows);
            WindowBehavior wBehavior = window.GetComponent<WindowBehavior>();

            if (wBehavior)
                wBehavior.FillWindowInfo(thisProgram, taskBarButtonSpace);
        }
    }
}