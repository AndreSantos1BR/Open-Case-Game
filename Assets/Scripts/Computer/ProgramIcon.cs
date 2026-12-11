using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class ProgramIcon : MonoBehaviour
{
    [SerializeField] GameObject programPrefab;
    [SerializeField] LocalizedString programName;
    [SerializeField] TextMeshProUGUI title;
    Button iconButton;
    [SerializeField] RectTransform programSpace;

    private void Start()
    {
        iconButton = GetComponent<Button>();

        if (iconButton)
            iconButton.onClick.AddListener(OpenProgram);
    }

    private void OnEnable()
    {
        // updates the title now and when the language changes
        programName.StringChanged += UpdateTitle;
    }

    private void OnDisable()
    {
        programName.StringChanged -= UpdateTitle;
    }

    private void OnDestroy()
    {
        if (iconButton)
            iconButton.onClick.RemoveListener(OpenProgram);
    }

    void UpdateTitle(string value)
    {
        if (title)
            title.text = value;
    }

    void OpenProgram()
    {
        if (programPrefab)
            Instantiate(programPrefab, programSpace);
    }
}