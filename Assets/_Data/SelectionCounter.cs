#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SelectionCounter
{
    static SelectionCounter()
    {
        Selection.selectionChanged += OnSelectionChanged;
    }

    private static void OnSelectionChanged()
    {
        // GameObject[] selectedObjects = Selection.gameObjects;
        // Transform[] selectedTransforms = Selection.transforms;
        // Debug.Log($"Selected GameObjects: {selectedObjects.Length} | Selected Transforms: {selectedTransforms.Length}");
    }
}
#endif