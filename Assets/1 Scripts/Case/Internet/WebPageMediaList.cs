
using System;
using System.Collections.Generic;
using System.IO;
using SimpleFileBrowser;
using UnityEngine;
using UnityEngine.UI;

public class WebPageMediaList : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button addButton;
    [SerializeField] private Transform content;
    [SerializeField] private WebPageMediaItemUI itemPrefab;

    [Header("File Type")]
    [SerializeField] private bool isVideo;
    [SerializeField] private Sprite videoIcon;

    private string assetsFolder;

    private readonly List<string> relativePaths =
        new List<string>();

    private readonly List<WebPageMediaItemUI> spawnedItems =
        new List<WebPageMediaItemUI>();

    private void Awake()
    {
        if (addButton != null)
            addButton.onClick.AddListener(OpenFileBrowser);
    }

    public void Configure(string folder)
    {
        assetsFolder = folder;

        if (!Directory.Exists(assetsFolder))
            Directory.CreateDirectory(assetsFolder);
    }

    public List<string> GetRelativePaths()
    {
        return new List<string>(relativePaths);
    }

    private void OpenFileBrowser()
    {
        if (string.IsNullOrEmpty(assetsFolder))
        {
            Debug.LogError("Media list has not been configured.");
            return;
        }

        if (FileBrowser.IsOpen)
            return;

        if (isVideo)
        {
            FileBrowser.SetFilters(
                true,
                new FileBrowser.Filter(
                    "Video Files",
                    ".mp4", ".mov", ".avi", ".webm"
                )
            );
        }
        else
        {
            FileBrowser.SetFilters(
                true,
                new FileBrowser.Filter(
                    "Image Files",
                    ".png", ".jpg", ".jpeg", ".webp"
                )
            );
        }

        FileBrowser.ShowLoadDialog(
            OnFilesSelected,
            null,
            FileBrowser.PickMode.Files,
            true,
            null,
            null,
            isVideo ? "Select Videos" : "Select Images",
            "Select"
        );
    }

    private void OnFilesSelected(string[] paths)
    {
        if (paths == null)
            return;

        foreach (string sourcePath in paths)
            CopySelectedFile(sourcePath);
    }

    private void CopySelectedFile(string sourcePath)
    {
        try
        {
            string originalName =
                FileBrowserHelpers.GetFilename(sourcePath);

            string extension =
                Path.GetExtension(originalName).ToLowerInvariant();

            if (!IsValidExtension(extension))
            {
                Debug.LogWarning(
                    $"Unsupported file type: {originalName}"
                );
                return;
            }

            byte[] fileBytes =
                FileBrowserHelpers.ReadBytesFromFile(sourcePath);

            string uniqueName =
                Guid.NewGuid().ToString("N") + extension;

            string destinationPath =
                Path.Combine(assetsFolder, uniqueName);

            File.WriteAllBytes(destinationPath, fileBytes);

            // Paths saved in JSON are relative to the page folder.
            string relativePath = "Assets/" + uniqueName;

            relativePaths.Add(relativePath);

            CreatePreview(
                destinationPath,
                relativePath,
                originalName
            );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Could not import file: {exception.Message}"
            );
        }
    }

    private bool IsValidExtension(string extension)
    {
        if (isVideo)
        {
            return extension == ".mp4" ||
                   extension == ".mov" ||
                   extension == ".avi" ||
                   extension == ".webm";
        }

        return extension == ".png" ||
               extension == ".jpg" ||
               extension == ".jpeg" ||
               extension == ".webp";
    }

    private void CreatePreview(
        string filePath,
        string relativePath,
        string displayName)
    {
        if (content == null || itemPrefab == null)
            return;

        WebPageMediaItemUI item =
            Instantiate(itemPrefab, content);

        Sprite preview = null;

        if (!isVideo)
        {
            byte[] bytes = File.ReadAllBytes(filePath);

            Texture2D texture = new Texture2D(2, 2);

            if (texture.LoadImage(bytes))
            {
                preview = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
            }
            else
            {
                Destroy(texture);
            }
        }
        else
        {
            preview = videoIcon;
        }

        item.Setup(
            displayName,
            preview,
            () => RemoveItem(relativePath, item)
        );

        spawnedItems.Add(item);
    }

    private void RemoveItem(
        string relativePath,
        WebPageMediaItemUI item)
    {
        relativePaths.Remove(relativePath);
        spawnedItems.Remove(item);

        string fileName = Path.GetFileName(relativePath);

        string filePath = Path.Combine(
            assetsFolder,
            fileName
        );

        if (File.Exists(filePath))
            File.Delete(filePath);

        if (item != null)
            Destroy(item.gameObject);
    }

    public void ClearItems()
    {
        foreach (WebPageMediaItemUI item in spawnedItems)
        {
            if (item != null)
                Destroy(item.gameObject);
        }

        spawnedItems.Clear();
        relativePaths.Clear();

        if (!string.IsNullOrEmpty(assetsFolder) &&
            Directory.Exists(assetsFolder))
        {
            foreach (string file in Directory.GetFiles(assetsFolder))
                File.Delete(file);
        }
    }
}
