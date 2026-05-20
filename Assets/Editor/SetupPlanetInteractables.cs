using UnityEngine;
using UnityEditor;


public class SetupPlanetInteractables : EditorWindow
{
    [MenuItem("Tools/Setup Interactables dos Planetas")]
    public static void Setup()
    {
        string[] planetNames = { "Sun", "Mercury", "Venus", "Earth", "Mars", "Jupiter", "Saturn", "Uranus", "Neptune" };

        foreach (string name in planetNames)
        {
            GameObject planet = GameObject.Find(name);
            if (planet == null) continue;

            // Adiciona XR Simple Interactable
            if (planet.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>() == null)
                Undo.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>(planet);

            // Adiciona PlanetInteractable
            PlanetInteractable pi = planet.GetComponent<PlanetInteractable>();
            if (pi == null) pi = Undo.AddComponent<PlanetInteractable>(planet);

            pi.planetName = name.ToLower();
            Debug.Log($"✅ {name} configurado!");
        }

        Debug.Log("✅ Todos os planetas configurados!");
    }
}