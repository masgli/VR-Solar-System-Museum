using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class CreatePlanetPivots : EditorWindow
{
    // Nomes exatos dos planetas na Hierarchy
    static readonly string[] planetNames = {
        "Jupiter", "Mars", "Mercury", "Neptune",
        "Saturn", "Uranus", "Venus", "Earth"
    };

    // Planetas que têm filhos extras que devem ir junto
    static readonly Dictionary<string, string[]> extraChildren = new Dictionary<string, string[]>
    {
        { "Saturn", new string[] { "Plane" } }
    };

    [MenuItem("Tools/Criar Pivots dos Planetas")]
    public static void CreatePivots()
    {
        // Busca o Sol
        GameObject sun = GameObject.Find("Sun");
        if (sun == null)
            Debug.LogWarning("⚠️ 'Sun' não encontrado. Arraste manualmente no Orbit Target.");

        // Deleta pivots velhos que sobraram errados
        foreach (string name in planetNames)
        {
            GameObject oldPivot = GameObject.Find(name + "_Pivot");
            if (oldPivot != null)
            {
                // Liberta os filhos antes de deletar
                List<Transform> children = new List<Transform>();
                foreach (Transform child in oldPivot.transform)
                    children.Add(child);

                foreach (Transform child in children)
                {
                    child.SetParent(null);
                    child.position = oldPivot.transform.position;
                }

                Undo.DestroyObjectImmediate(oldPivot);
            }
        }

        // Deleta pivots extras gerados errado (ex: Plane_Pivot, Sun_Pivot)
        string[] wrongPivots = { "Plane_Pivot", "Sun_Pivot", "Light_Pivot" };
        foreach (string name in wrongPivots)
        {
            GameObject wrong = GameObject.Find(name);
            if (wrong != null)
            {
                foreach (Transform child in wrong.transform)
                    child.SetParent(null);
                Undo.DestroyObjectImmediate(wrong);
            }
        }

        // Cria os pivots certos
        foreach (string planetName in planetNames)
        {
            GameObject planet = GameObject.Find(planetName);
            if (planet == null)
            {
                Debug.LogWarning($"⚠️ Planeta '{planetName}' não encontrado na cena.");
                continue;
            }

            // Cria pivot na posição do planeta
            GameObject pivot = new GameObject(planetName + "_Pivot");
            Undo.RegisterCreatedObjectUndo(pivot, "Criar Pivot");
            pivot.transform.position = planet.transform.position;
            pivot.transform.rotation = Quaternion.identity;
            pivot.transform.localScale = Vector3.one;

            // Parenta o planeta ao pivot
            Undo.SetTransformParent(planet.transform, pivot.transform, "Parentar Planeta");

            // Parenta filhos extras (ex: anéis do Saturno)
            if (extraChildren.ContainsKey(planetName))
            {
                foreach (string childName in extraChildren[planetName])
                {
                    GameObject extra = GameObject.Find(childName);
                    if (extra != null)
                        Undo.SetTransformParent(extra.transform, pivot.transform, "Parentar Filho Extra");
                }
            }

            // Adiciona PlanetMovement
            PlanetMovement pm = pivot.AddComponent<PlanetMovement>();
            if (sun != null)
                pm.orbitTarget = sun.transform;
        }

        Debug.Log("✅ Pivots criados corretamente para todos os planetas!");
    }
}