
using UnityEngine;
using UnityEditor;

public class ShiftHallBottomProbesForward
{
    [MenuItem("Tools/Museum/Shift Hall Bottom Probes")]
    static void ShiftBottomProbes()
    {
        GameObject hall = GameObject.Find("Probes_Hall");

        if (hall == null)
        {
            Debug.LogError("Probes_Hall not found!");
            return;
        }

        LightProbeGroup group =
            hall.GetComponent<LightProbeGroup>();

        if (group == null)
        {
            Debug.LogError("Light Probe Group not found!");
            return;
        }

        Vector3[] positions = group.probePositions;

        if (positions.Length == 0)
        {
            Debug.LogError("No probes found!");
            return;
        }

        Undo.RecordObject(group, "Shift Bottom Hall Probes");

        // Find the lowest row (smallest local Z)
        float lowestZ = float.MaxValue;

        foreach (Vector3 p in positions)
        {
            if (p.z < lowestZ)
                lowestZ = p.z;
        }

        // Move only probes in the bottom row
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

        Debug.Log("Moved " + moved +
                  " bottom probes by +0.5 on Z.");
    }
}
