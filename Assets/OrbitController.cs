using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitController : MonoBehaviour
{
    public static OrbitController Instance;

    private PlanetMovement[] allPlanets;
    private bool isPaused = false;

    private float[] originalOrbitSpeeds;
    private float[] originalSelfSpeeds;
    private Quaternion[] originalRotations;
    private Vector3[] originalPositions;

    void Awake()
    {
        Instance = this;
    }

    void Start()
{
    allPlanets = FindObjectsOfType<PlanetMovement>();

    originalOrbitSpeeds = new float[allPlanets.Length];
    originalSelfSpeeds = new float[allPlanets.Length];
    originalRotations = new Quaternion[allPlanets.Length];
    originalPositions = new Vector3[allPlanets.Length];

    for (int i = 0; i < allPlanets.Length; i++)
    {
        originalOrbitSpeeds[i] = allPlanets[i].orbitSpeed;
        originalSelfSpeeds[i] = allPlanets[i].selfRotationSpeed;
        originalRotations[i] = allPlanets[i].transform.rotation;
        originalPositions[i] = allPlanets[i].transform.position;

        // Começa pausado
        allPlanets[i].orbitSpeed = 0f;
        allPlanets[i].selfRotationSpeed = 0f;
    }

    isPaused = true;
}

    void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
                TogglePause();

            if (Keyboard.current.oKey.wasPressedThisFrame)
                ResetOrbits();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        foreach (PlanetMovement planet in allPlanets)
        {
            if (isPaused)
            {
                planet.orbitSpeed = 0f;
                planet.selfRotationSpeed = 0f;
            }
            else
            {
                int i = System.Array.IndexOf(allPlanets, planet);
                planet.orbitSpeed = originalOrbitSpeeds[i];
                planet.selfRotationSpeed = originalSelfSpeeds[i];
            }
        }
    }

    public void ResetOrbits()
    {
        // Reseta posição e rotação
        for (int i = 0; i < allPlanets.Length; i++)
        {
            allPlanets[i].transform.position = originalPositions[i];
            allPlanets[i].transform.rotation = originalRotations[i];
            allPlanets[i].orbitSpeed = 0f;
            allPlanets[i].selfRotationSpeed = 0f;
        }
        // Fica pausado após resetar
        isPaused = true;
    }
}