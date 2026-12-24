
using UnityEngine;
using UnityEditor;

public static class ResetBlendshapes
{
    [MenuItem("GameObject/Reset All Blendshapes to Zero", false, 20)]
    private static void ResetAllBlendshapes()
    {
        GameObject selectedObject = Selection.activeGameObject;

        if (selectedObject == null)
            return;

        SkinnedMeshRenderer[] renderers =
            selectedObject.GetComponentsInChildren<SkinnedMeshRenderer>(true);

        int totalReset = 0;

        foreach (SkinnedMeshRenderer renderer in renderers)
        {
            if (renderer.sharedMesh == null)
                continue;

            int blendshapeCount = renderer.sharedMesh.blendShapeCount;

            for (int i = 0; i < blendshapeCount; i++)
            {
                renderer.SetBlendShapeWeight(i, 0f);
                totalReset++;
            }

            EditorUtility.SetDirty(renderer);
        }

        Debug.Log(
            $"Reset {totalReset} blendshapes on {selectedObject.name}."
        );
    }

    [MenuItem("GameObject/Reset All Blendshapes to Zero", true)]
    private static bool ValidateResetAllBlendshapes()
    {
        return Selection.activeGameObject != null;
    }
}
