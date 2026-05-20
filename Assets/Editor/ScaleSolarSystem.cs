using UnityEngine;
using UnityEditor;

public class ScaleSolarSystem : EditorWindow
{
    [MenuItem("Tools/Miniaturizar Sistema Solar")]
    public static void Miniaturize()
    {
        // Centro da plataforma
        Vector3 platformCenter = new Vector3(-41f, 5f, 18f);
        float scale = 0.0001f; // reduz tudo pra caber em ~20 unidades

        string[] pivotNames = {
            "Mercury_Pivot", "Venus_Pivot", "Earth_Pivot", "Mars_Pivot",
            "Jupiter_Pivot", "Saturn_Pivot", "Uranus_Pivot", "Neptune_Pivot"
        };

        GameObject sun = GameObject.Find("Sun");
        if (sun != null)
        {
            Undo.RecordObject(sun.transform, "Miniaturizar");
            sun.transform.position = platformCenter;
            sun.transform.localScale = new Vector3(5000f * scale, 5000f * scale, 5000f * scale);
        }

        foreach (string name in pivotNames)
        {
            GameObject pivot = GameObject.Find(name);
            if (pivot == null) continue;
            Undo.RecordObject(pivot.transform, "Miniaturizar");
            pivot.transform.position = platformCenter;
        }

        Debug.Log("✅ Sistema solar miniaturizado acima da plataforma!");
    }
}