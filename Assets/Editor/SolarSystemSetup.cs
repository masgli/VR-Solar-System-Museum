using UnityEngine;
using UnityEditor;

public class SolarSystemSetup : EditorWindow
{
    struct PlanetData
    {
        public string pivotName;
        public float distance;
        public float orbitSpeed;
        public float selfSpeed;
        public float size;

        public PlanetData(string pivot, float dist, float orbit, float self, float sz)
        {
            pivotName = pivot; distance = dist;
            orbitSpeed = orbit; selfSpeed = self; size = sz;
        }
    }

    static readonly PlanetData[] planets = {
        new PlanetData("Mercury_Pivot",  3f,  15f,  8f,  0.3f),
        new PlanetData("Venus_Pivot",    5f,  11f,  5f,  0.7f),
        new PlanetData("Earth_Pivot",    7f,   9f, 20f,  0.8f),
        new PlanetData("Mars_Pivot",     9f,   7f, 18f,  0.5f),
        new PlanetData("Jupiter_Pivot", 12f,   4f, 35f,  2.0f),
        new PlanetData("Saturn_Pivot",  15f,   3f, 30f,  1.7f),
        new PlanetData("Uranus_Pivot",  18f,   2f, 25f,  1.2f),
        new PlanetData("Neptune_Pivot", 21f, 1.5f, 22f,  1.1f),
    };

    [MenuItem("Tools/Setup Completo do Sistema Solar")]
    public static void SetupSolarSystem()
    {
        // Centro da plataforma
        Vector3 center = new Vector3(-41f, 2f, 18f);

        GameObject sun = GameObject.Find("Sun");
        if (sun == null) { Debug.LogError("❌ Sol não encontrado!"); return; }

        Undo.RecordObject(sun.transform, "Setup Sol");
        sun.transform.position = center;
        sun.transform.rotation = Quaternion.identity;
        sun.transform.localScale = Vector3.one * 1.5f;

        foreach (PlanetData data in planets)
        {
            GameObject pivot = GameObject.Find(data.pivotName);
            if (pivot == null) { Debug.LogWarning($"⚠️ {data.pivotName} não encontrado."); continue; }

            // Pivot no centro junto com o Sol
            Undo.RecordObject(pivot.transform, "Setup Pivot");
            pivot.transform.position = center;
            pivot.transform.rotation = Quaternion.identity;
            pivot.transform.localScale = Vector3.one;

            // PlanetMovement
            PlanetMovement pm = pivot.GetComponent<PlanetMovement>();
            if (pm == null) pm = Undo.AddComponent<PlanetMovement>(pivot);
            Undo.RecordObject(pm, "Setup PM");
            pm.orbitTarget = sun.transform;
            pm.orbitSpeed = data.orbitSpeed;
            pm.selfRotationSpeed = data.selfSpeed;
            pm.tiltAxis = Vector3.up;

            // Filhos
            int i = 0;
            foreach (Transform child in pivot.transform)
            {
                Undo.RecordObject(child, "Setup Filho");
                child.localPosition = new Vector3(data.distance, 0, 0);
                child.localRotation = Quaternion.identity;
                if (i == 0)
                    child.localScale = Vector3.one * data.size;
                else // anéis Saturno
                    child.localScale = new Vector3(data.size * 2.5f, 0.05f, data.size * 2.5f);
                i++;
            }
        }

        Debug.Log("✅ Sistema Solar configurado no centro da plataforma!");
    }
}