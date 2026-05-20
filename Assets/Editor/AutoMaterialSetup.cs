using UnityEngine;
using UnityEditor;
using System.IO;

public class AutoMaterialSetupCustom
{
    [MenuItem("Tools/Auto Setup Solar System")]
    static void Setup()
    {
        string texturesPath = "Assets";

        string[] textureGuids = AssetDatabase.FindAssets("t:Texture", new[] { texturesPath });

        foreach (string guid in textureGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Texture tex = AssetDatabase.LoadAssetAtPath<Texture>(path);

            string name = Path.GetFileNameWithoutExtension(path).ToLower();

            string planet = "";

            if (name.Contains("earth")) planet = "Earth";
            else if (name.Contains("mars")) planet = "Mars";
            else if (name.Contains("jupiter")) planet = "Jupiter";
            else if (name.Contains("saturn")) planet = "Saturn";
            else if (name.Contains("uranus")) planet = "Uranus";
            else if (name.Contains("neptune")) planet = "Neptune";
            else if (name.Contains("venus")) planet = "Venus";
            else if (name.Contains("mercury")) planet = "Mercury";
            else if (name.Contains("sun")) planet = "Sun";

            if (planet == "") continue;

            string matPath = "Assets/Materials/" + planet + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, matPath);
            }

            // Base map (textura principal)
            if (!name.Contains("bump") && !name.Contains("normal") && !name.Contains("alpha"))
            {
                mat.SetTexture("_BaseMap", tex);
            }

            // Normal / bump
            if (name.Contains("bump") || name.Contains("normal"))
            {
                mat.EnableKeyword("_NORMALMAP");
                mat.SetTexture("_BumpMap", tex);
            }

            // Emission (pro sol)
            if (planet == "Sun")
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap", tex);
                mat.SetColor("_EmissionColor", Color.white * 4f);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Sistema solar configurado automaticamente!");
    }
}