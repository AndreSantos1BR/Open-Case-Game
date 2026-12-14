using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class WindowBehavior : MonoBehaviour
{
    // window control
    [Header("Window Control")]
    [SerializeField] Button minButton;
    [SerializeField] Button maxRestoreButton;
    [SerializeField] Button closeButton;

    [Header("Max/ Restore Sprites")]
    [SerializeField] Sprite maxSprite; // TODO: custom sprite
    [SerializeField] Sprite restoreSprite; // TODO: custom sprite
    
    Image maxRestoreImage;
    bool IsMaximized;

    public bool IsMinimized { get; private set; }

    // task bar
    [SerializeField] GameObject taskBarButtonPrefab;
    GameObject taskBarButton; // the instance

    [Header("Program ID")]
    [SerializeField] Image programIcon;
    [SerializeField] TextMeshProUGUI titleText;
    Program thisProgram;
    LocalizedString localizedTitle;

    // size and position
    RectTransform rect;
    Vector2 restoredPosition;

    // Canvas group to minimize and restore up
    CanvasGroup canvasGroup;

    private void Awake()
    {
        rect = (RectTransform)transform;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        if (!IsMinimized)
            SetVisible(true);
    }

    public void FillWindowInfo(Program program, RectTransform taskBar)
    {
        // in case it is called twice
        UnsubscribeTitle();

        thisProgram = program;
        if (thisProgram == null) return;

        if (programIcon) programIcon.sprite = thisProgram.programIcon;

        // own copy of the localized string, updates now and on locale change
        if (thisProgram.programName != null)
        {
            localizedTitle = thisProgram.programName;
            localizedTitle.StringChanged += UpdateTitle;
        }

        // starting size
        if (thisProgram.defaultWindowSize != Vector2.zero)
            rect.sizeDelta = thisProgram.defaultWindowSize;

        // buttons
        if (maxRestoreButton)
        {
            maxRestoreImage = maxRestoreButton.GetComponent<Image>();
            maxRestoreButton.onClick.AddListener(ToggleMaximize);
        }
        if (minButton) minButton.onClick.AddListener(Minimize);
        if (closeButton) closeButton.onClick.AddListener(CloseProgram);

        UpdateMaxRestoreIcon();

        // task bar button
        if (taskBarButtonPrefab && taskBar)
        {
            taskBarButton = Instantiate(taskBarButtonPrefab, taskBar);

            TaskBarButton tb = taskBarButton.GetComponent<TaskBarButton>();
            if (tb)
                tb.FillTaskBarInfo(thisProgram, this);
        }
    }

    // called on start and on locale change
    void UpdateTitle(string value)
    {
        if (titleText)
            titleText.text = value;
    }

    void UnsubscribeTitle()
    {
        if (localizedTitle != null)
            localizedTitle.StringChanged -= UpdateTitle;

        localizedTitle = null;
    }

    // change icon according with the window's condition
    void UpdateMaxRestoreIcon()
    {
        if (maxRestoreImage)
            maxRestoreImage.sprite = IsMaximized ? restoreSprite : maxSprite;
    }

    private void OnDestroy()
    {
        UnsubscribeTitle();

        if (maxRestoreButton) maxRestoreButton.onClick.RemoveListener(ToggleMaximize);
        if (minButton) minButton.onClick.RemoveListener(Minimize);
        if (closeButton) closeButton.onClick.RemoveListener(CloseProgram);

        if (taskBarButton)
            Destroy(taskBarButton);
    }

    void SetVisible(bool visible)
    {
        if (!canvasGroup) return;

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
    }

    public void Minimize()
    {
        IsMinimized = true;
        SetVisible(false);
    }

    public void RestoreUp()
    {
        IsMinimized = false;
        SetVisible(true);
        transform.SetAsLastSibling(); // bring to front
    }

    void ToggleMaximize()
    {
        if (IsMaximized)
            RestoreDown();
        else
            Maximize();
    }

    void RestoreDown()
    {
        if (!IsMaximized) return;
        IsMaximized = false;

        // resize to thisProgram.defaultSmallerWindowSize
        if (thisProgram != null && thisProgram.defaultSmallerWindowSize != Vector2.zero)
            rect.sizeDelta = thisProgram.defaultSmallerWindowSize;

        rect.anchoredPosition = restoredPosition;

        UpdateMaxRestoreIcon();
    }

    void Maximize()
    {
        if (IsMaximized) return;
        IsMaximized = true;

        // remember position before maximizing
        restoredPosition = rect.anchoredPosition;

        // resize to thisProgram.maxWindowSize
        if (thisProgram != null && thisProgram.maxWindowSize != Vector2.zero)
            rect.sizeDelta = thisProgram.maxWindowSize;

        rect.anchoredPosition = Vector2.zero;
        transform.SetAsLastSibling();

        UpdateMaxRestoreIcon();
    }

    void CloseProgram()
    {
        Destroy(gameObject);
    }
}