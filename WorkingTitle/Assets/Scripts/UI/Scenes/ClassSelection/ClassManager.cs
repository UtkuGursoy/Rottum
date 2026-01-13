using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Collections.Generic;

public class ClassManager : MonoBehaviour
{
    public static ClassManager Instance { get; private set; }

    [SerializeField] TMP_Text SelectedClass;
    [SerializeField] Image InfoPanelImage;
    [SerializeField] Image tag1, tag2, tag3, tag4;

    Image[] tagsImages;
    List<MonsterCard.Tag> currentTagEnums;
    CardBase.CardClass currentClass;
    Color defaultTextColor;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        tagsImages = new[] { tag1, tag2, tag3, tag4 };
        RefreshUI();
    }

    public void ChangeClass() => RefreshUI();

    void RefreshUI()
    {
        currentClass = PlayerManager.Instance.LocalHumanPlayer.PlayerState.playerClass.Value;
        currentTagEnums = ClassTags.TagsByClass.TryGetValue(currentClass, out var list)
            ? list : new List<MonsterCard.Tag>();

        // sample each tag hover-corner color
        var tagHexes = currentTagEnums
            .Select(tag =>
            {
                var spr = Resources.Load<Sprite>($"AllTagHovers/{tag}");
                if (spr?.texture is Texture2D tex && tex.isReadable)
                {
                    var c = tex.GetPixel(0, tex.height - 1);
                    return "#" + ColorUtility.ToHtmlStringRGB(c);
                }
                return "#FFFFFF";
            })
            .ToList();

        // set full description with colored tags
        SelectedClass.text = ClassDescriptions.GetFullDescription(currentClass, tagHexes);

        if (ColorManager.ClassColors.TryGetValue(currentClass, out var hexBg)
            && ColorUtility.TryParseHtmlString(hexBg, out var bg))
            InfoPanelImage.color = bg;

        if (ColorManager.ClassDescriptionTextColor.TryGetValue(currentClass, out var hexText)
            && ColorUtility.TryParseHtmlString(hexText, out var txtCol))
            defaultTextColor = txtCol;
        SelectedClass.color = defaultTextColor;

        var tagNames = currentTagEnums.Select(t => t.ToString()).ToArray();
        for (int i = 0; i < tagsImages.Length; i++)
        {
            var img = tagsImages[i];
            if (i < tagNames.Length)
            {
                img.sprite = Resources.Load<Sprite>($"AllTags/{tagNames[i]}");
                img.gameObject.SetActive(img.sprite != null);
                img.raycastTarget = img.sprite != null;
                var hover = img.GetComponent<TagHoverClass>()
                            ?? img.gameObject.AddComponent<TagHoverClass>();
                hover.index = i;
            }
            else
            {
                img.gameObject.SetActive(false);
                img.raycastTarget = false;
            }
        }
    }

    public void ShowTagByIndex(int i)
    {
        if (i < 0 || i >= currentTagEnums.Count) return;
        for (int j = 0; j < tagsImages.Length; j++)
            tagsImages[j].gameObject.SetActive(j == i);

        var tag = currentTagEnums[i];
        SelectedClass.text = $"{tag}: {MonsterTagDescriptions.Descriptions[tag].UserFacingDescription}";

        var hover = Resources.Load<Sprite>($"AllTagHovers/{tag}");
        if (hover?.texture is Texture2D tex && tex.isReadable)
        {
            var col = tex.GetPixel(0, tex.height - 1);
            InfoPanelImage.color = col;
            var brightness = (col.r + col.g + col.b) / 3f;
            SelectedClass.color = brightness > 0.8f ? Color.black : defaultTextColor;
        }
    }

    public void ResetInfo() => RefreshUI();
}
