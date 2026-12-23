using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Attach to a shimmy object (e.g. BookcaseShimmy, ShimmyFork) to get
/// "Clone North / West / East / South" buttons in the Inspector.
///
/// Cloning copies the entire GameObject (all children and components) as a
/// sibling of the original, placed directly adjacent to it in the clicked
/// world direction:
///   North = +Z, South = -Z, East = +X, West = -X
///
/// The distance is computed automatically from the object's world bounds so
/// the clone lines up flush against the original. Use extraSpacing to add
/// a gap.
/// </summary>
public class ShimmyCloneTool : MonoBehaviour
{
#if UNITY_EDITOR
    public float extraSpacing = 0f;
    public float fallbackDistance = 4f;

    private void OnInspectorGUI()
    {
        // Draw our two public fields (a MonoBehaviour can't call DrawDefaultInspector,
        // so we draw them explicitly here).
        extraSpacing = EditorGUILayout.FloatField(
            new GUIContent("Extra Spacing", "Extra gap (in world units) added between the original and the clone."),
            extraSpacing);
        if (extraSpacing < 0f) extraSpacing = 0f;

        fallbackDistance = EditorGUILayout.FloatField(
            new GUIContent("Fallback Distance", "Distance to use when the object has no renderers to measure."),
            fallbackDistance);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Clone Shimmy Object", EditorStyles.boldLabel);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Clone North (+Z)")) CloneInDirection(Vector3.forward, "North");
        if (GUILayout.Button("Clone South (-Z)")) CloneInDirection(-Vector3.forward, "South");
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Clone East (+X)")) CloneInDirection(Vector3.right, "East");
        if (GUILayout.Button("Clone West (-X)")) CloneInDirection(-Vector3.right, "West");
        GUILayout.EndHorizontal();
    }

    private void CloneInDirection(Vector3 direction, string label)
    {
        // Instantiate the whole hierarchy (children + components) as a sibling.
        GameObject clone = (GameObject)UnityEngine.Object.Instantiate(gameObject, transform.parent);

        // Register with Undo so Ctrl+Z destroys the clone and restores the parent's child list.
        Undo.RegisterCreatedObjectUndo(clone, "Clone Shimmy Object");
        if (transform.parent != null)
            Undo.RecordObject(transform.parent, "Clone Shimmy Object");

        clone.name = gameObject.name + " (Clone " + label + ")";

        // Place it directly adjacent to the original in the clicked direction.
        float distance = MeasureAxisExtent(direction) + extraSpacing;
        clone.transform.position = transform.position + direction * distance;
        clone.transform.rotation = transform.rotation;

        EditorUtility.SetDirty(gameObject);
        EditorUtility.SetDirty(clone);

        Selection.activeGameObject = clone;
        Debug.Log($"Cloned '{gameObject.name}' to {label}: {clone.transform.position}");
    }

    /// <summary>
    /// Returns the full world-space extent of this object along the given axis
    /// (the object's size measured across that axis, accounting for rotation).
    /// </summary>
    private float MeasureAxisExtent(Vector3 direction)
    {
        Bounds? bounds = null;
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (!r) continue;
            if (bounds == null) bounds = r.bounds;
            else bounds.Value.Encapsulate(r.bounds);
        }

        if (bounds == null || bounds.Value.extents.sqrMagnitude < 0.0001f)
            return fallbackDistance;

        Vector3 size = bounds.Value.size;
        if (Mathf.Abs(direction.x) > 0.5f) return size.x;
        if (Mathf.Abs(direction.z) > 0.5f) return size.z;
        return size.y;
    }
#endif
}
