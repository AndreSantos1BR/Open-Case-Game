
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WebPageMediaItemUI : MonoBehaviour
{
    [SerializeField] private Image previewImage;
    [SerializeField] private TMP_Text fileNameText;
    [SerializeField] private Button removeButton;

    public void Setup(
        string fileName,
        Sprite preview,
        Action onRemove)
    {
        if (fileNameText != null)
            fileNameText.text = fileName;

        if (previewImage != null)
        {
            previewImage.sprite = preview;
            previewImage.enabled = preview != null;
        }

        if (removeButton != null)
        {
            removeButton.onClick.RemoveAllListeners();
            removeButton.onClick.AddListener(
                () => onRemove?.Invoke()
            );
        }
    }
}
