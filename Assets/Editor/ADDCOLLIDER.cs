using UnityEngine;
using UnityEditor;

public class AddPlanetColliders : EditorWindow
{
    static readonly string[] planetNames = {
        "Sun", "Mercury", "Venus", "Earth", "Mars",
        "Jupiter", "Saturn", "Uranus", "Neptune", "Rings"
    };

    [MenuItem("Tools/Adicionar Colliders nos Planetas")]
    public static void AddColliders()
    {
        foreach (string planetName in planetNames)
        {
            GameObject planet = GameObject.Find(planetName);
            if (planet == null) { Debug.LogWarning($"⚠️ {planetName} não encontrado."); continue; }

            if (planet.GetComponent<Collider>() != null) continue;

            Undo.AddComponent<SphereCollider>(planet);
            Debug.Log($"✅ Collider adicionado em {planetName}");
        }

        Debug.Log("✅ Colliders adicionados em todos os planetas!");
    }
}