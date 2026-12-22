
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GenerateArtworkCartels
{
    private const float CanvasScale = 0.0015f;
    private const float DisplayDistance = 3.5f;

    private const int PanelWidth = 800;
    private const int PanelHeight = 500;

    private class ArtworkData
    {
        public string title;
        public string period;
        public string origin;
        public string description;

        public ArtworkData(
            string title,
            string period,
            string origin,
            string description)
        {
            this.title = title;
            this.period = period;
            this.origin = origin;
            this.description = description;
        }
    }

    private static readonly string[] artworkNames =
    {
        "Oeuvre_Aspatharia",
        "Oeuvre_Astraea",
        "Oeuvre_BronzeGarcon",
        "Oeuvre_Harkhebit",
        "Oeuvre_Horus",
        "Oeuvre_Khafre",
        "Oeuvre_SarcophageLions",
        "Oeuvre_Stereoscope",
        "Oeuvre_Venus"
    };

    private static readonly ArtworkData[] metadata =
    {
        new ArtworkData(
            "Aspatharia",
            "Identification to verify",
            "Origin to verify",
            "The exact historical identity and date of this artwork must be confirmed using its museum collection record."
        ),

        new ArtworkData(
            "Astraea",
            "Ancient Greek mythology",
            "Ancient Greek cultural tradition",
            "Astraea is a figure in Greek mythology associated with justice and innocence. The date and origin of this particular artwork require confirmation."
        ),

        new ArtworkData(
            "The Bronze Boy",
            "Date to verify",
            "Origin to verify",
            "A bronze representation of a young male figure. Its artist, date and original provenance require confirmation."
        ),

        new ArtworkData(
            "Sarcophagus of Harkhebit",
            "Late Period, 26th Dynasty",
            "Saqqara, Egypt",
            "The sarcophagus belonged to Harkhebit, an important Egyptian official. It dates to the Late Period of ancient Egypt."
        ),

        new ArtworkData(
            "Horus",
            "Ancient Egyptian religion",
            "Ancient Egypt",
            "Horus was a major Egyptian deity associated with the sky, kingship and protection. The date of this representation requires confirmation."
        ),

        new ArtworkData(
            "Khafre",
            "Old Kingdom, 4th Dynasty",
            "Giza, Egypt",
            "Khafre was an Egyptian pharaoh of the Fourth Dynasty, associated with the Giza pyramid complex. The exact identity of this representation should be checked."
        ),

        new ArtworkData(
            "Sarcophagus with Lions",
            "Date to verify",
            "Origin to verify",
            "A sarcophagus decorated with lion imagery. Its precise date, culture and archaeological provenance require confirmation."
        ),

        new ArtworkData(
            "Stereoscope",
            "19th century technology",
            "Origin to verify",
            "A stereoscope is an optical viewing device that combines two images to create an impression of three-dimensional depth. The date of this example requires confirmation."
        ),

        new ArtworkData(
            "Venus",
            "Greco-Roman artistic tradition",
            "Mediterranean cultural tradition",
            "Venus is the Roman goddess associated with love and beauty, corresponding to the Greek goddess Aphrodite. The identity and date of this particular representation require confirmation."
        )
    };

    [MenuItem("Tools/Museum/Generate Artwork Cartels")]
    public static void Generate()
    {
        GameObject horus = GameObject.Find("Oeuvre_Horus");

        if (horus == null)
        {
            Debug.LogError("Cannot find Oeuvre_Horus.");
            return;
        }

        Transform template = horus.transform.Find("Cartel");

        if (template == null)
        {
            Debug.LogError("Horus Cartel template is missing.");
            return;
        }

        int generated = 0;
        int skipped = 0;

        for (int i = 0; i < artworkNames.Length; i++)
        {
            GameObject artwork = GameObject.Find(artworkNames[i]);

            if (artwork == null)
            {
                Debug.LogWarning(
                    "Artwork not found: " + artworkNames[i]);
                skipped++;
                continue;
            }

            Transform cartel = artwork.transform.Find("Cartel");

            if (cartel == null)
            {
                GameObject copy = Object.Instantiate(
                    template.gameObject,
                    artwork.transform,
                    false
                );

                Undo.RegisterCreatedObjectUndo(
                    copy, "Generate Artwork Cartel");

                copy.name = "Cartel";
                cartel = copy.transform;
            }

            Undo.RecordObject(artwork, "Configure Artwork Cartel");

            ConfigureCartel(
                artwork,
                cartel,
                metadata[i]
            );

            PanneauInfo info =
                artwork.GetComponent<PanneauInfo>();

            if (info == null)
            {
                info = Undo.AddComponent<PanneauInfo>(artwork);
            }

            SerializedObject serializedInfo =
                new SerializedObject(info);

            serializedInfo.FindProperty("panneau")
                .objectReferenceValue = cartel.gameObject;

            serializedInfo.FindProperty("distanceAffichage")
                .floatValue = DisplayDistance;

            serializedInfo.ApplyModifiedProperties();

            EditorUtility.SetDirty(artwork);
            EditorUtility.SetDirty(info);

            generated++;
        }

        EditorSceneManager.MarkSceneDirty(
            SceneManager.GetActiveScene());

        Debug.Log(
            "Cartel generation finished. Configured: " +
            generated + " | Missing artworks: " + skipped
        );
    }

    private static void ConfigureCartel(
        GameObject artwork,
        Transform cartel,
        ArtworkData data)
    {
        cartel.gameObject.SetActive(true);

        Canvas canvas = cartel.GetComponent<Canvas>();

        if (canvas == null)
            canvas = cartel.gameObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;

        RectTransform panelRect =
            cartel.GetComponent<RectTransform>();

        panelRect.sizeDelta =
            new Vector2(PanelWidth, PanelHeight);

        panelRect.localScale =
            Vector3.one * CanvasScale;

        PositionBesideArtwork(artwork, panelRect);

        // Background
        Transform fond = FindChild(cartel, "Fond");

        if (fond != null)
        {
            RectTransform bgRect =
                fond.GetComponent<RectTransform>();

            if (bgRect != null)
            {
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.offsetMin = Vector2.zero;
                bgRect.offsetMax = Vector2.zero;
            }

            Image image = fond.GetComponent<Image>();

            if (image != null)
            {
                image.enabled = true;
                image.color = new Color32(38, 50, 56, 245);
            }

            fond.SetAsFirstSibling();
        }

        // Text layout
        ConfigureText(cartel, "TexteTitre",
            data.title, 46,
            new Vector2(0, 175),
            new Vector2(740, 90),
            TextAlignmentOptions.Center);

        ConfigureText(cartel, "TexteEpoque",
            "Period: " + data.period, 29,
            new Vector2(0, 85),
            new Vector2(740, 65),
            TextAlignmentOptions.Center);

        ConfigureText(cartel, "TexteOrigine",
            "Origin: " + data.origin, 29,
            new Vector2(0, 15),
            new Vector2(740, 65),
            TextAlignmentOptions.Center);

        ConfigureText(cartel, "TexteDescription",
            data.description, 27,
            new Vector2(0, -105),
            new Vector2(700, 180),
            TextAlignmentOptions.TopLeft);

        EditorUtility.SetDirty(cartel.gameObject);
    }

    private static void PositionBesideArtwork(
        GameObject artwork,
        RectTransform panelRect)
    {
        Renderer[] renderers =
            artwork.GetComponentsInChildren<Renderer>(true);

        if (renderers.Length == 0)
        {
            Debug.LogWarning(
                "No Renderer found on " + artwork.name +
                ". Keeping the existing Cartel position."
            );
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        float sideOffset = bounds.extents.x + 0.55f;

        float heightOffset = Mathf.Clamp(
            bounds.extents.y * 0.55f,
            0.8f,
            1.35f
        );

        Vector3 worldPosition =
            bounds.center +
            artwork.transform.right * sideOffset +
            Vector3.up * heightOffset;

        panelRect.localPosition =
            artwork.transform.InverseTransformPoint(worldPosition);

        panelRect.localRotation = Quaternion.identity;
    }

    private static void ConfigureText(
        Transform cartel,
        string objectName,
        string value,
        float fontSize,
        Vector2 position,
        Vector2 size,
        TextAlignmentOptions alignment)
    {
        Transform child = FindChild(cartel, objectName);

        if (child == null)
        {
            Debug.LogWarning(
                "Missing text object: " + objectName);
            return;
        }

        RectTransform rect =
            child.GetComponent<RectTransform>();

        if (rect == null)
            return;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;

        TMP_Text text = child.GetComponent<TMP_Text>();

        if (text == null)
            return;

        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Normal;
        text.color = Color.white;
        text.alignment = alignment;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.margin = new Vector4(8, 8, 8, 8);
        text.lineSpacing = 2;
        text.enableAutoSizing = false;

        EditorUtility.SetDirty(text);
        EditorUtility.SetDirty(rect);
    }

    private static Transform FindChild(
        Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;

            Transform result = FindChild(child, childName);

            if (result != null)
                return result;
        }

        return null;
    }
}
