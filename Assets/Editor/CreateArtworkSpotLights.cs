using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class CreateArtworkSpotLights
{
    [MenuItem("Tools/Create Artwork Spot Lights")]
    public static void CreateLights()
    {
        string[] artworkNames =
        {
            "Oeuvre_Horus",
            "Oeuvre_Khafre",
            "Oeuvre_Harkhebit",
            "Oeuvre_BronzeGarcon",
            "Oeuvre_SarcophageLions",
            "Oeuvre_Venus",
            "Oeuvre_Aspatharia",
            "Oeuvre_Astraea",
            "Oeuvre_Stereoscope"
        };

        if (GameObject.Find("SPOT_LIGHTS_OEUVRES") != null)
        {
            Debug.LogWarning(
                "Artwork Spot Lights already exist. No duplicates created."
            );
            return;
        }

        GameObject group = new GameObject("SPOT_LIGHTS_OEUVRES");

        GameObject system = GameObject.Find("SYSTEME");

        if (system != null)
            group.transform.SetParent(system.transform, true);

        int created = 0;

        foreach (string artworkName in artworkNames)
        {
            GameObject artwork = GameObject.Find(artworkName);

            if (artwork == null)
            {
                Debug.LogWarning("Artwork not found: " + artworkName);
                continue;
            }

            Renderer[] renderers =
                artwork.GetComponentsInChildren<Renderer>(true);

            if (renderers.Length == 0)
            {
                Debug.LogWarning("No Renderer found: " + artworkName);
                continue;
            }

            Bounds bounds = renderers[0].bounds;

            foreach (Renderer renderer in renderers)
                bounds.Encapsulate(renderer.bounds);

            Vector3 target = bounds.center;

            // Position the light above the artwork.
            Vector3 lightPosition =
                target + Vector3.up * (bounds.extents.y + 2f);

            GameObject lightObject =
                new GameObject("Spot_" + artworkName);

            lightObject.transform.SetParent(group.transform, true);
            lightObject.transform.position = lightPosition;
            lightObject.transform.rotation =
                Quaternion.LookRotation(target - lightPosition);

            Light spot = lightObject.AddComponent<Light>();

            spot.type = LightType.Spot;
            spot.lightmapBakeType = LightmapBakeType.Mixed;
            spot.color = new Color(1f, 244f / 255f, 229f / 255f);
            spot.intensity = 8f;
            spot.range = 12f;
            spot.spotAngle = 45f;
            spot.innerSpotAngle = 25f;
            spot.shadows = LightShadows.None;

            created++;
        }

        Undo.RegisterCreatedObjectUndo(
            group, "Create Artwork Spot Lights"
        );

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

        Debug.Log("Created " + created + " artwork Spot Lights.");
    }
}