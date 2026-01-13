using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Linq;
using System;

public class TagHoverBaker : EditorWindow
{
    private enum CardType { Monster, Spell }

     [Header("1) Select Tag Type")]
    [SerializeField] private CardType _cardType = CardType.Monster;

    [Header("2) Drag your EmojiTags folder here (must be under Assets)")]
    [SerializeField] private DefaultAsset _emojiInputFolder;

    [Header("3) Set an existing (or new) output folder under Assets")]
    [SerializeField] private string _outputFolder = "Assets/Resources/BakedTagHovers";

    [Header("4) Drag your Baking Scene here (e.g., Assets/_BakeScene.unity)")]
    [SerializeField] private SceneAsset _bakeSceneAsset;

    private const string BAKING_SCENE_PATH_KEY = "TagHoverBaker_BakingScenePath";

    [MenuItem("Tools/Tag Hover Baker")]
    public static void ShowWindow()
    {
        var window = GetWindow<TagHoverBaker>("Tag Hover Baker");
        string scenePath = EditorPrefs.GetString(BAKING_SCENE_PATH_KEY, "");
        if (!string.IsNullOrEmpty(scenePath))
        {
            window._bakeSceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
        }
    }

    private void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "1) Ensure your _BakeScene has a Canvas, and directly under it a 'Panel' GameObject " +
            "(with an Image component for the background), " +
            "which in turn has 'SelectedTag' (Image) and 'TagDescription' (TMP_Text) children.\n" +
            "2) Drag your EmojiTags folder here\n" +
            "3) Choose or type an output folder under Assets\n" +
            "4) Drag your dedicated _BakeScene here\n" +
            "5) Click Bake All Tag Hovers",
            MessageType.Info);

        _emojiInputFolder = (DefaultAsset)EditorGUILayout.ObjectField("EmojiTags Folder", _emojiInputFolder, typeof(DefaultAsset), false);
        _outputFolder = EditorGUILayout.TextField("Output Folder", _outputFolder);
        _bakeSceneAsset = (SceneAsset)EditorGUILayout.ObjectField("Baking Scene", _bakeSceneAsset, typeof(SceneAsset), false);

        if (_bakeSceneAsset != null)
        {
            EditorPrefs.SetString(BAKING_SCENE_PATH_KEY, AssetDatabase.GetAssetPath(_bakeSceneAsset));
        }

        GUI.enabled = CanBake();
        if (GUILayout.Button("Bake All Tag Hovers"))
            BakeAll();
        GUI.enabled = true;
    }

    private bool CanBake()
        => _emojiInputFolder != null
        && !string.IsNullOrEmpty(_outputFolder)
        && _bakeSceneAsset != null;

    private void BakeAll()
    {
        if (!CanBake())
        {
            Debug.LogError("[Baker] Cannot bake. Please fill all required fields.");
            return;
        }

        EnsureOutputFolderExists();
        var inputPath = AssetDatabase.GetAssetPath(_emojiInputFolder);
        var pngFiles = Directory.GetFiles(inputPath, "*.png");

        var originalActiveScene = EditorSceneManager.GetActiveScene();
        var originalActiveScenePath = originalActiveScene.path;

        var bakeScenePath = AssetDatabase.GetAssetPath(_bakeSceneAsset);
        if (string.IsNullOrEmpty(bakeScenePath))
        {
            Debug.LogError("[Baker] Baking Scene asset path is invalid.");
            return;
        }

        var bakeScene = EditorSceneManager.OpenScene(bakeScenePath, OpenSceneMode.Additive);
        if (!bakeScene.IsValid() || !bakeScene.isLoaded)
        {
            Debug.LogError($"[Baker] Failed to open baking scene: {bakeScenePath}");
            EditorSceneManager.OpenScene(originalActiveScenePath, OpenSceneMode.Single);
            return;
        }
        EditorSceneManager.SetActiveScene(bakeScene);

        Canvas sceneCanvas = FindFirstObjectByType<Canvas>();
        Camera sceneCamera = FindFirstObjectByType<Camera>();

        if (sceneCanvas == null)
        {
            Debug.LogError("[Baker] No Canvas found in the baking scene. Please set up the _BakeScene correctly.");
            EditorSceneManager.OpenScene(originalActiveScenePath, OpenSceneMode.Single);
            return;
        }
        if (sceneCamera == null)
        {
            Debug.LogError("[Baker] No Camera found in the baking scene. Please set up the _BakeScene correctly.");
            EditorSceneManager.OpenScene(originalActiveScenePath, OpenSceneMode.Single);
            return;
        }

        if (sceneCanvas.renderMode == RenderMode.ScreenSpaceCamera || sceneCanvas.renderMode == RenderMode.WorldSpace)
        {
            sceneCanvas.worldCamera = sceneCamera;
        }

        // --- Store original camera settings to restore later ---
        // This is crucial now that we temporarily change camera settings for rendering
        CameraClearFlags originalClearFlags = sceneCamera.clearFlags;
        Color originalBackgroundColor = sceneCamera.backgroundColor;
        bool originalOrthographic = sceneCamera.orthographic;


        // These camera settings are specifically for setting up the view of the UI,
        // but the 'clearFlags' and 'backgroundColor' will be handled inside RenderToTexture for transparency.
        sceneCamera.orthographic = true;
        // We do NOT set clearFlags here to SolidColor black. We want the camera to clear to transparent initially.
        // The Panel's Image component will provide the solid color.

        RectTransform panelTf;
        Image selectedTagImg;
        TMP_Text tagDescriptionTxt;
        Image panelImage; // Variable to hold the Panel's Image component

        if (!TryFindUIComponentsInSceneHierarchy(sceneCanvas.gameObject, out panelTf, out panelImage, out selectedTagImg, out tagDescriptionTxt))
        {
            Debug.LogError("[Baker] Critical: Failed to find UI components in the _BakeScene hierarchy. Please verify 'Panel' is direct child of Canvas, and 'SelectedTag'/'TagDescription' are children of 'Panel'.");
            EditorSceneManager.OpenScene(originalActiveScenePath, OpenSceneMode.Single);
            return;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(panelTf);
        int bakeWidth = Mathf.RoundToInt(panelTf.rect.width);
        int bakeHeight = Mathf.RoundToInt(panelTf.rect.height);

        if (bakeWidth <= 0 || bakeHeight <= 0)
        {
            Debug.LogError("[Baker] Panel's RectTransform has zero or negative width/height after layout rebuild. Cannot bake.");
            EditorSceneManager.OpenScene(originalActiveScenePath, OpenSceneMode.Single);
            return;
        }
        Debug.Log($"[Baker] Baking resolution derived from Panel: {bakeWidth}x{bakeHeight}");

        sceneCamera.orthographicSize = bakeHeight / 2f;
        // Position camera to align with the panel. This might need fine-tuning in your scene.
        // For UI rendered by a camera, (0,0) of the camera view typically aligns with the center of the UI element
        // if the UI element's pivot is at its center and the canvas is configured for it.
        // Adjusting Z for 2D UI is often just pushing it back from the camera.
        sceneCamera.transform.localPosition = new Vector3(panelTf.anchoredPosition.x, panelTf.anchoredPosition.y, -10f);

        Sprite originalSelectedTagSprite = selectedTagImg.sprite;
        string originalTagDescriptionText = tagDescriptionTxt.text;
        // Store original colors to restore them
        Color originalPanelColor = panelImage.color;
        Color originalTagDescriptionColor = tagDescriptionTxt.color;

        foreach (var file in pngFiles)
        {
            var tagName = Path.GetFileNameWithoutExtension(file);
            BakeSingleTagExistingInstance(inputPath, tagName, panelTf, panelImage, selectedTagImg, tagDescriptionTxt, sceneCamera, bakeWidth, bakeHeight);
        }

        // Restore UI component states
        selectedTagImg.sprite = originalSelectedTagSprite;
        tagDescriptionTxt.text = originalTagDescriptionText;
        panelImage.color = originalPanelColor;
        tagDescriptionTxt.color = originalTagDescriptionColor;

        LayoutRebuilder.ForceRebuildLayoutImmediate(panelTf);

        // --- Restore original camera settings ---
        sceneCamera.clearFlags = originalClearFlags;
        sceneCamera.backgroundColor = originalBackgroundColor;
        sceneCamera.orthographic = originalOrthographic; // Restore orthographic state too

        EditorSceneManager.CloseScene(bakeScene, true);

        EditorSceneManager.OpenScene(originalActiveScenePath, OpenSceneMode.Single);
        Debug.Log("[Baker] All Tag Hovers baked and returned to original scene.");
    }

    private void EnsureOutputFolderExists()
    {
        if (!AssetDatabase.IsValidFolder(_outputFolder))
        {
            var parent = Path.GetDirectoryName(_outputFolder);
            var leaf = Path.GetFileName(_outputFolder);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }

    private Texture2D LoadTextureReadable(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null && !importer.isReadable)
        {
            importer.isReadable = true;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private Sprite LoadTagSprite(string folderPath, string tagName)
    {
        var assetPath = Path.Combine(folderPath, $"{tagName}.png");
        assetPath = assetPath.Replace("\\", "/");
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    // In TagHoverBaker.cs

    private void BakeSingleTagExistingInstance(
        string inputPath,
        string tagName,
        RectTransform panelTf,
        Image panelImage,
        Image selectedTagImg,
        TMP_Text tagDescriptionTxt,
        Camera bakeCamera,
        int bakeWidth,
        int bakeHeight
    )
    {
        var sprite = LoadTagSprite(inputPath, tagName);
        string description;
        if (_cardType == CardType.Monster)
            description = TagDescriptionFromName(tagName);
        else
            description = SpellDescriptionFromName(tagName);
        var imageTexturePath = Path.Combine(inputPath, $"{tagName}.png").Replace("\\", "/");
        Texture2D sourceTexture = LoadTextureReadable(imageTexturePath);

        if (sprite == null)
        {
            Debug.LogError($"[Baker] Missing sprite for '{tagName}'");
            return;
        }
        if (sourceTexture == null)
        {
            Debug.LogError($"[Baker] Failed to load readable texture for '{tagName}'. Ensure 'Read/Write Enabled' is set for source images.");
            return;
        }

        Color dominantColor = GetAverageColor(sourceTexture);

        Color textColor = GetContrastColor(dominantColor);
        tagDescriptionTxt.color = textColor;

        selectedTagImg.sprite = sprite;
        selectedTagImg.SetNativeSize();
        tagDescriptionTxt.text = description;

        LayoutRebuilder.ForceRebuildLayoutImmediate(panelTf);

        var baked = RenderToTexture(bakeCamera, bakeWidth, bakeHeight, dominantColor);

        SaveTexture(tagName, baked);
    }

    private bool TryFindUIComponentsInSceneHierarchy(
        GameObject rootGameObject, // This will be the Canvas GameObject
        out RectTransform panelTf,
        out Image panelImage,
        out Image selectedTagImg,
        out TMP_Text tagDescriptionTxt
    )
    {
        panelTf = null;
        panelImage = null;
        selectedTagImg = null;
        tagDescriptionTxt = null;

        Debug.Log($"[Baker] (TryFindUIComponents) Searching under root: '{rootGameObject.name}'");

        Transform foundPanelTransform = rootGameObject.transform.Find("Panel");
        panelTf = foundPanelTransform as RectTransform;

        if (panelTf == null)
        {
            Debug.LogError($"[Baker] (TryFindUIComponents) Failed to find RectTransform named 'Panel' under '{rootGameObject.name}'. Expected 'Canvas' -> 'Panel'.");
            return false;
        }
        Debug.Log($"[Baker] (TryFindUIComponents) Found Panel: '{panelTf.name}'");

        panelImage = panelTf.GetComponent<Image>();
        if (panelImage == null)
        {
            Debug.LogError($"[Baker] (TryFindUIComponents) 'Panel' ('{panelTf.name}') does not have an Image component. Please add one to your Panel.");
            return false;
        }
        Debug.Log($"[Baker] (TryFindUIComponents) Found Image component on Panel: '{panelImage.name}'");

        Transform foundSelectedTagTransform = panelTf.Find("SelectedTag");
        if (foundSelectedTagTransform == null)
        {
            Debug.LogError($"[Baker] (TryFindUIComponents) Failed to find 'SelectedTag' as a direct child of 'Panel' ('{panelTf.name}'). Check spelling and hierarchy.");
            string childrenNames = "Panel children: ";
            foreach (Transform child in panelTf)
            {
                childrenNames += $"'{child.name}' ";
            }
            Debug.LogError($"[Baker] (TryFindUIComponents) {childrenNames}");
            return false;
        }

        selectedTagImg = foundSelectedTagTransform.GetComponent<Image>();
        if (selectedTagImg == null)
        {
            Debug.LogError($"[Baker] (TryFindUIComponents) 'SelectedTag' ('{foundSelectedTagTransform.name}') was found but does NOT have an Image component.");
            return false;
        }
        Debug.Log($"[Baker] (TryFindUIComponents) Found SelectedTag Image component on: '{foundSelectedTagTransform.name}'");

        Transform foundTagDescriptionTransform = panelTf.Find("TagDescription");
        if (foundTagDescriptionTransform == null)
        {
            Debug.LogError($"[Baker] (TryFindUIComponents) Failed to find 'TagDescription' as a direct child of 'Panel' ('{panelTf.name}'). Check spelling and hierarchy.");
            string childrenNames = "Panel children: ";
            foreach (Transform child in panelTf)
            {
                childrenNames += $"'{child.name}' ";
            }
            Debug.LogError($"[Baker] (TryFindUIComponents) {childrenNames}");
            return false;
        }

        tagDescriptionTxt = foundTagDescriptionTransform.GetComponent<TMP_Text>();
        if (tagDescriptionTxt == null)
        {
            Debug.LogError($"[Baker] (TryFindUIComponents) 'TagDescription' ('{foundTagDescriptionTransform.name}') was found but does NOT have a TMP_Text component.");
            return false;
        }
        Debug.Log($"[Baker] (TryFindUIComponents) Found TagDescription TMP_Text component on: '{foundTagDescriptionTransform.name}'");

        return true;
    }

    // In TagHoverBaker.cs

    private Texture2D RenderToTexture(Camera cam, int width, int height, Color backgroundColor)
    {

        CameraClearFlags originalCamClearFlags = cam.clearFlags;
        Color originalCamBackgroundColor = cam.backgroundColor;

        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = backgroundColor;

        var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;

        var prev = RenderTexture.active;
        cam.Render(); // Render the scene with the UI onto the RenderTexture
        RenderTexture.active = rt;

        var tex = new Texture2D(width, height, TextureFormat.ARGB32, false);
        tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        tex.Apply();

        RenderTexture.active = prev;
        rt.Release();
        cam.targetTexture = null;

        // Restore original camera clear settings
        cam.clearFlags = originalCamClearFlags;
        cam.backgroundColor = originalCamBackgroundColor;

        return tex;
    }

    private void SaveTexture(string tagName, Texture2D tex)
    {
        var bytes = tex.EncodeToPNG(); // PNG supports alpha channel
        var outPath = Path.Combine(_outputFolder, $"{tagName}.png");
        File.WriteAllBytes(outPath, bytes);

        AssetDatabase.ImportAsset(outPath);
        TextureImporter importer = AssetImporter.GetAtPath(outPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            // Ensure PNG is imported with alpha channel
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        Debug.Log($"[Baker] Wrote {outPath}");
    }

    private Color GetAverageColor(Texture2D tex)
    {
        if (tex == null) return Color.white;

        Color[] pixels = tex.GetPixels();
        float r = 0, g = 0, b = 0;
        int count = 0;

        foreach (Color pixel in pixels)
        {
            // Only consider non-transparent pixels for color averaging
            // This prevents transparent areas from diluting the color.
            if (pixel.a > 0.01f) // A small threshold to ignore nearly fully transparent pixels
            {
                r += pixel.r;
                g += pixel.g;
                b += pixel.b;
                count++;
            }
        }

        if (count == 0)
        {
            // If all pixels are transparent, return a default opaque color
            Debug.LogWarning("[Baker] All pixels in source image were transparent. Defaulting to opaque white background.");
            return Color.white; // Still return an opaque color for the Panel's background
        }

        // Return the average color with full opacity (alpha = 1f)
        return new Color(r / count, g / count, b / count, 1f);
    }

    private Color GetContrastColor(Color backgroundColor)
    {
        float luminance = (0.299f * backgroundColor.r + 0.587f * backgroundColor.g + 0.114f * backgroundColor.b);
        return (luminance > 0.5f) ? Color.black : Color.white;
    }

    public static bool TryParseTag(string tagName, out MonsterCard.Tag result)
    {
        if (System.Enum.TryParse(tagName, ignoreCase: true, out result))
            return true;
        Debug.LogWarning($"Could not parse '{tagName}' into MonsterCard.Tag");
        result = MonsterCard.Tag.Normal;
        return false;
    }

    private string TagDescriptionFromName(string tagName)
    {
        if (TryParseTag(tagName, out var t)
        && MonsterTagDescriptions.Descriptions.TryGetValue(t, out var d))
        {
            return $"{tagName}: {d.UserFacingDescription}";
        }
        return $"{tagName}: (no description)";
    }
    
    private string SpellDescriptionFromName(string tagName)
    {
        if (TryParseSpell(tagName, out var effect)
        && SpellTagDescriptions.Descriptions.TryGetValue(effect, out var d))
        {
            return $"{d.UserFacingDescription}";
        }
        else
        {
            Debug.LogWarning($"[Baker] No Spell-description for '{tagName}'");
            return $"{tagName}";
        }
    }

    private bool TryParseSpell(string tagName, out SpellCard.SpellEffect result)
    {
        return System.Enum.TryParse(tagName, ignoreCase: true, out result);
    }

}