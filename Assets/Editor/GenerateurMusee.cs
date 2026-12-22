
using UnityEngine;
using UnityEditor;

public class ArrangeHallProbesTool
{
    [MenuItem("Tools/Museum/Arrange Hall Probes")]
    static void Arrange()
    {
        // Find Probes_Hall automatically
        GameObject hall = GameObject.Find("Probes_Hall");

        if (hall == null)
        {
            Debug.LogError("Probes_Hall was not found in the scene!");
            return;
        }

        LightProbeGroup group =
            hall.GetComponent<LightProbeGroup>();

        if (group == null)
        {
            Debug.LogError("Light Probe Group component not found!");
            return;
        }

        Vector3[] positions = group.probePositions;

        if (positions.Length == 0)
        {
            Debug.LogError("No probes found!");
            return;
        }

        Undo.RecordObject(group, "Arrange Hall Probes");

        // Find the lowest Z row
        float lowestZ = float.MaxValue;

        foreach (Vector3 p in positions)
        {
            if (p.z < lowestZ)
                lowestZ = p.z;
        }

        // Move only the lowest row toward +Z
        int moved = 0;

        for (int i = 0; i < positions.Length; i++)
        {
            if (Mathf.Abs(positions[i].z - lowestZ) < 0.01f)
            {
                positions[i].z += 0.5f;
                moved++;
            }
        }

        group.probePositions = positions;

        EditorUtility.SetDirty(group);

        Debug.Log(
            "Probes_Hall: moved " + moved +
            " bottom probes by +0.5 on Z."
        );
    }
}
