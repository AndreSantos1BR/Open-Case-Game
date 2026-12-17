
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WebPageCreator : MonoBehaviour
{
    [Serializable]
    public class HostPanelUI
    {
        [Header("Panel")]
        public GameObject panel;

        [Header("WikItAll")]
        public TMP_InputField wikiCategory;
        public TMP_InputField wikiAuthor;
        public TMP_InputField wikiContent;
        public TMP_InputField wikiTopics;

        [Header("Facekut")]
        public TMP_InputField facekutName;
        public TMP_InputField facekutFriends;
        public TMP_InputField facekutAge;
        public TMP_InputField facekutSchool;
        public TMP_InputField facekutInterests;
        public TMP_InputField facekutAboutMe;
        public TMP_InputField facekutCity;
        public TMP_InputField facekutStatus;
        public TMP_InputField facekutPosts;

        [Header("GarageSale")]
        public TMP_InputField garageDescription;
        public TMP_InputField garagePrice;
        public TMP_InputField garageContact;
        public TMP_InputField garageCountry;
        public TMP_InputField garageCity;
        public TMP_InputField garageCategory;

        [Header("News / GhostWatch")]
        public TMP_InputField articleAuthor;
        public TMP_InputField articleDate;
        public TMP_InputField articleContent;

        [Header("Dynamic Media Lists")]
        public WebPageMediaList images;
        public WebPageMediaList videos;

        [Header("Facekut Photos")]
        public WebPageMediaList facekutPhotos;
    }

    [Header("Common Fields")]
    [SerializeField] private TMP_Dropdown hostDropdown;
    [SerializeField] private TMP_InputField titleInput;
    [SerializeField] private TMP_InputField keywordsInput;

    [Header("Host Panels")]
    [SerializeField] private HostPanelUI[] hostPanels;

    [Header("Confirmation Windows")]
    [SerializeField] private GameObject clearConfirmationWindow;
    [SerializeField] private GameObject saveConfirmationWindow;

    [SerializeField] private Button clearButton;
    [SerializeField] private Button saveButton;

    [SerializeField] private Button confirmClearButton;
    [SerializeField] private Button cancelClearButton;

    [SerializeField] private Button confirmSaveButton;
    [SerializeField] private Button cancelSaveButton;

    [Header("Save Settings")]
    [SerializeField] private string rootFolderName = "CreatedWebPages";
    [SerializeField] private string assetsFolderName = "Assets";

    private string currentPageId;
    private string currentPageFolder;
    private string currentAssetsFolder;

    private WebPage.Host SelectedHost =>
        (WebPage.Host)Mathf.Clamp(
            hostDropdown.value,
            0,
            Enum.GetValues(typeof(WebPage.Host)).Length - 1
        );

    private void Awake()
    {
        if (hostDropdown != null)
            hostDropdown.onValueChanged.AddListener(OnHostChanged);

        if (clearButton != null)
            clearButton.onClick.AddListener(OpenClearConfirmation);

        if (saveButton != null)
            saveButton.onClick.AddListener(OpenSaveConfirmation);

        if (confirmClearButton != null)
            confirmClearButton.onClick.AddListener(ClearCurrentPage);

        if (cancelClearButton != null)
            cancelClearButton.onClick.AddListener(CloseClearConfirmation);

        if (confirmSaveButton != null)
            confirmSaveButton.onClick.AddListener(SaveCurrentPage);

        if (cancelSaveButton != null)
            cancelSaveButton.onClick.AddListener(CloseSaveConfirmation);

        if (clearConfirmationWindow != null)
            clearConfirmationWindow.SetActive(false);

        if (saveConfirmationWindow != null)
            saveConfirmationWindow.SetActive(false);

        OnHostChanged(hostDropdown != null ? hostDropdown.value : 0);

        CreateNewPageFolder();
    }

    private void OnHostChanged(int selectedIndex)
    {
        if (hostPanels == null)
            return;

        for (int i = 0; i < hostPanels.Length; i++)
        {
            if (hostPanels[i] == null || hostPanels[i].panel == null)
                continue;

            hostPanels[i].panel.SetActive(i == selectedIndex);
        }
    }

    #region Confirmation Windows

    public void OpenClearConfirmation()
    {
        if (clearConfirmationWindow != null)
            clearConfirmationWindow.SetActive(true);
    }

    public void CloseClearConfirmation()
    {
        if (clearConfirmationWindow != null)
            clearConfirmationWindow.SetActive(false);
    }

    public void OpenSaveConfirmation()
    {
        if (saveConfirmationWindow != null)
            saveConfirmationWindow.SetActive(true);
    }

    public void CloseSaveConfirmation()
    {
        if (saveConfirmationWindow != null)
            saveConfirmationWindow.SetActive(false);
    }

    #endregion

    #region Folder Management

    private void CreateNewPageFolder()
    {
        string rootPath = Path.Combine(
            Application.persistentDataPath,
            rootFolderName
        );

        Directory.CreateDirectory(rootPath);

        int pageNumber = 1;

        while (Directory.Exists(
            Path.Combine(rootPath, $"page_{pageNumber:000}")))
        {
            pageNumber++;
        }

        currentPageId = Guid.NewGuid().ToString("N");

        currentPageFolder = Path.Combine(
            rootPath,
            $"page_{pageNumber:000}"
        );

        currentAssetsFolder = Path.Combine(
            currentPageFolder,
            assetsFolderName
        );

        Directory.CreateDirectory(currentAssetsFolder);

        ConfigureMediaLists();
    }

    private void ConfigureMediaLists()
    {
        if (hostPanels == null)
            return;

        foreach (HostPanelUI panel in hostPanels)
        {
            if (panel == null)
                continue;

            if (panel.images != null)
                panel.images.Configure(currentAssetsFolder);

            if (panel.videos != null)
                panel.videos.Configure(currentAssetsFolder);

            if (panel.facekutPhotos != null)
                panel.facekutPhotos.Configure(currentAssetsFolder);
        }
    }

    #endregion

    #region Save

    public void SaveCurrentPage()
    {
        CloseSaveConfirmation();

        if (hostPanels == null ||
            hostPanels.Length <= (int)SelectedHost)
        {
            Debug.LogError("WebPageCreator: Host panel configuration is incomplete.");
            return;
        }

        WebPageSaveData data = BuildPageData();

        string json = JsonUtility.ToJson(data, true);

        string jsonPath = Path.Combine(
            currentPageFolder,
            "page.json"
        );

        try
        {
            File.WriteAllText(jsonPath, json);

            Debug.Log($"Web page saved successfully: {jsonPath}");
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Failed to save web page: {exception.Message}"
            );
        }
    }

    private WebPageSaveData BuildPageData()
    {
        HostPanelUI ui = hostPanels[(int)SelectedHost];

        WebPageSaveData data = new WebPageSaveData
        {
            id = currentPageId,
            host = SelectedHost,
            title = GetText(titleInput),
            keywords = SplitList(GetText(keywordsInput))
        };

        switch (SelectedHost)
        {
            case WebPage.Host.WikItAll:
                data.wikItAll = new WikItAllSaveData
                {
                    category = GetText(ui.wikiCategory),
                    author = GetText(ui.wikiAuthor),
                    content = GetText(ui.wikiContent),
                    topics = SplitList(GetText(ui.wikiTopics)),
                    pictures = GetMedia(ui.images),
                    videos = GetMedia(ui.videos)
                };
                break;

            case WebPage.Host.Facekut:
                data.facekut = new FacekutSaveData
                {
                    name = GetText(ui.facekutName),
                    friends = SplitList(GetText(ui.facekutFriends)),
                    age = ParseInt(GetText(ui.facekutAge)),
                    school = GetText(ui.facekutSchool),
                    interests = SplitList(GetText(ui.facekutInterests)),
                    aboutMe = GetText(ui.facekutAboutMe),
                    city = GetText(ui.facekutCity),
                    status = GetText(ui.facekutStatus),
                    photos = GetMedia(ui.facekutPhotos),
                    posts = BuildPosts(GetText(ui.facekutPosts))
                };
                break;

            case WebPage.Host.GarageSale:
                data.garageSale = new GarageSaleSaveData
                {
                    description = GetText(ui.garageDescription),
                    price = ParseFloat(GetText(ui.garagePrice)),
                    contactInfo = GetText(ui.garageContact),
                    country = GetText(ui.garageCountry),
                    city = GetText(ui.garageCity),
                    category = GetText(ui.garageCategory),
                    pictures = GetMedia(ui.images),
                    videos = GetMedia(ui.videos)
                };
                break;

            case WebPage.Host.ICSTNews:
                data.icstNews = BuildArticle(ui);
                break;

            case WebPage.Host.GhostWatch:
                data.ghostWatch = BuildArticle(ui);
                break;
        }

        return data;
    }

    private ArticleSaveData BuildArticle(HostPanelUI ui)
    {
        return new ArticleSaveData
        {
            author = GetText(ui.articleAuthor),
            date = GetText(ui.articleDate),
            content = GetText(ui.articleContent),
            pictures = GetMedia(ui.images),
            videos = GetMedia(ui.videos)
        };
    }

    private List<FacekutPostSaveData> BuildPosts(string text)
    {
        List<FacekutPostSaveData> posts =
            new List<FacekutPostSaveData>();

        foreach (string line in SplitList(text))
        {
            posts.Add(new FacekutPostSaveData
            {
                text = line
            });
        }

        return posts;
    }

    #endregion

    #region Clear

    public void ClearCurrentPage()
    {
        CloseClearConfirmation();

        ClearInput(titleInput);
        ClearInput(keywordsInput);

        if (hostPanels != null)
        {
            foreach (HostPanelUI panel in hostPanels)
            {
                if (panel == null)
                    continue;

                ClearInput(panel.wikiCategory);
                ClearInput(panel.wikiAuthor);
                ClearInput(panel.wikiContent);
                ClearInput(panel.wikiTopics);

                ClearInput(panel.facekutName);
                ClearInput(panel.facekutFriends);
                ClearInput(panel.facekutAge);
                ClearInput(panel.facekutSchool);
                ClearInput(panel.facekutInterests);
                ClearInput(panel.facekutAboutMe);
                ClearInput(panel.facekutCity);
                ClearInput(panel.facekutStatus);
                ClearInput(panel.facekutPosts);

                ClearInput(panel.garageDescription);
                ClearInput(panel.garagePrice);
                ClearInput(panel.garageContact);
                ClearInput(panel.garageCountry);
                ClearInput(panel.garageCity);
                ClearInput(panel.garageCategory);

                ClearInput(panel.articleAuthor);
                ClearInput(panel.articleDate);
                ClearInput(panel.articleContent);

                if (panel.images != null)
                    panel.images.ClearItems();

                if (panel.videos != null)
                    panel.videos.ClearItems();

                if (panel.facekutPhotos != null)
                    panel.facekutPhotos.ClearItems();
            }
        }

        if (currentPageFolder != null &&
            Directory.Exists(currentPageFolder))
        {
            Directory.Delete(currentPageFolder, true);
        }

        CreateNewPageFolder();

        if (hostDropdown != null)
            hostDropdown.value = 0;

        OnHostChanged(0);
    }

    #endregion

    #region Helpers

    private static string GetText(TMP_InputField input)
    {
        return input != null ? input.text.Trim() : string.Empty;
    }

    private static void ClearInput(TMP_InputField input)
    {
        if (input != null)
            input.text = string.Empty;
    }

    private static List<string> SplitList(string value)
    {
        List<string> result = new List<string>();

        if (string.IsNullOrWhiteSpace(value))
            return result;

        string[] entries = value.Split(
            new[] { '\n', '\r', ',' },
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string entry in entries)
        {
            string cleaned = entry.Trim();

            if (!string.IsNullOrEmpty(cleaned))
                result.Add(cleaned);
        }

        return result;
    }

    private static int ParseInt(string value)
    {
        return int.TryParse(value, out int result) ? result : 0;
    }

    private static float ParseFloat(string value)
    {
        if (float.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out float result))
        {
            return result;
        }

        if (float.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            out result))
        {
            return result;
        }

        return 0f;
    }

    private static List<string> GetMedia(WebPageMediaList list)
    {
        return list != null
            ? list.GetRelativePaths()
            : new List<string>();
    }

    #endregion
}
