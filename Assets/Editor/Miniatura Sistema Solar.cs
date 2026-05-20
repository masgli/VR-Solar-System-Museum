using UnityEngine;
using UnityEditor;

public class MiniaturizeSolarSystem : EditorWindow
{
    static readonly string[] pivotNames = {
        "Mercury_Pivot", "Venus_Pivot", "Earth_Pivot", "Mars_Pivot",
        "Jupiter_Pivot", "Saturn_Pivot", "Uranus_Pivot", "Neptune_Pivot"
    };

    [MenuItem("Tools/Miniaturizar Sistema Solar")]
    public static void Miniaturize()
    {
        float scaleFactor = 0.033f; // reduz ~30x pra caber na plataforma
        Vector3 center = new Vector3(-41f, 2f, 18f); // centro da plataforma

        // Sol
        GameObject sun = GameObject.Find("Sun");
        if (sun != null)
        {
            Undo.RecordObject(sun.transform, "Miniaturizar Sol");
            sun.transform.position = center;
            sun.transform.localScale *= scaleFactor;
        }

        // Pivots e filhos
        foreach (string pivotName in pivotNames)
        {
            GameObject pivot = GameObject.Find(pivotName);
            if (pivot == null) continue;

            Undo.RecordObject(pivot.transform, "Miniaturizar Pivot");
            pivot.transform.position = center;

            foreach (Transform child in pivot.transform)
            {
                Undo.RecordObject(child, "Miniaturizar Filho");
                // Reduz a posição local (distância ao Sol)
                child.localPosition *= scaleFactor;
                // Reduz o tamanho do planeta
                child.localScale *= scaleFactor;
            }
        }

        Debug.Log("✅ Sistema Solar miniaturizado!");
    }
}