using UnityEngine;
using UnityEditor;

public class SetupPlanetLayer : EditorWindow
{
    static readonly string[] planetNames = {
        "Sun", "Mercury", "Venus", "Earth", "Mars",
        "Jupiter", "Saturn", "Uranus", "Neptune", "Rings"
    };

    [MenuItem("Tools/Configurar Layer dos Planetas")]
    public static void Setup()
    {
        // Verifica se o layer "Planets" existe
        int planetLayer = LayerMask.NameToLayer("Planets");
        if (planetLayer == -1)
        {
            Debug.LogError("❌ Layer 'Planets' não existe! Cria ele primeiro em Edit → Project Settings → Tags and Layers");
            return;
        }

        foreach (string name in planetNames)
        {
            GameObject obj = GameObject.Find(name);
            if (obj == null) continue;

            Undo.RecordObject(obj, "Set Planet Layer");
            obj.layer = planetLayer;
            Debug.Log($"✅ Layer 'Planets' aplicado em {name}");
        }

        Debug.Log("✅ Pronto! Agora configure o Culling Mask da luz ambiente.");
    }
}