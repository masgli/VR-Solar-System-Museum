using UnityEngine;
using UnityEditor;

public class AddColliders : EditorWindow
{
    [MenuItem("Tools/Adicionar Colliders SciFi")]
    public static void AddMeshColliders()
    {
        // Pega todos os objetos com MeshFilter na cena
        MeshFilter[] meshFilters = GameObject.FindObjectsOfType<MeshFilter>();
        int count = 0;

        foreach (MeshFilter mf in meshFilters)
        {
            string name = mf.gameObject.name.ToLower();

            // Ignora planetas e sol
            if (name.Contains("sun") || name.Contains("earth") || name.Contains("jupiter") ||
                name.Contains("mars") || name.Contains("mercury") || name.Contains("neptune") ||
                name.Contains("saturn") || name.Contains("uranus") || name.Contains("venus") ||
                name.Contains("plane"))
                continue;

            // Só adiciona se ainda não tiver collider
            if (mf.gameObject.GetComponent<Collider>() != null) continue;

            Undo.AddComponent<MeshCollider>(mf.gameObject);
            count++;
        }

        Debug.Log($"✅ Colliders adicionados em {count} objetos!");
    }
}