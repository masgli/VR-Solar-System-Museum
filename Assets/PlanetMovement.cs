using UnityEngine;

public class PlanetMovement : MonoBehaviour
{
    [Header("Órbita ao redor do Sol")]
    public Transform orbitTarget;
    public float orbitSpeed = 30f;

    [Header("Rotação própria do planeta")]
    public float selfRotationSpeed = 150f;
    public Vector3 tiltAxis = Vector3.up;

    void Update()
    {
        if (orbitTarget != null)
        {
            transform.RotateAround(
                orbitTarget.position,
                Vector3.up,
                orbitSpeed * Time.deltaTime
            );
        }

        transform.Rotate(tiltAxis, selfRotationSpeed * Time.deltaTime, Space.Self);
    }
}