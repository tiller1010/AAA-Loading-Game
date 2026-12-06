using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Invisible))]
public class InvisibleEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();

        Invisible[] allInvisibles = GameObject.FindObjectsByType<Invisible>(FindObjectsSortMode.None);
        int activeCount = 0;
        int inactiveCount = 0;

        foreach (var item in allInvisibles)
        {
            Renderer renderer = item.gameObject.GetComponent<Renderer>();
            if (renderer.enabled) activeCount++;
            else inactiveCount++;
        }

        string buttonText = "Show All Invisible Objects";
        if (activeCount > 0)
        {
            buttonText = "Hide All Invisible Objects";
        }

        if (GUILayout.Button(buttonText))
        {
            if (activeCount > 0)
            {
                foreach (var item in allInvisibles)
                {
                    Renderer renderer = item.gameObject.GetComponent<Renderer>();
                    renderer.enabled = false;
                }
                //Debug.Log($"Hid {activeCount} active invisible objects.");
            }
            else if (inactiveCount > 0)
            {
                foreach (var item in allInvisibles)
                {
                    Renderer renderer = item.gameObject.GetComponent<Renderer>();
                    renderer.enabled = true;
                }
                //Debug.Log($"Showed {inactiveCount} inactive invisible objects.");
            }
        }
    }
}
