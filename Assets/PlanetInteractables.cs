using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PlanetInteractable : MonoBehaviour
{
    public string planetName;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactable;

    void Start()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        if (interactable != null)
            interactable.selectEntered.AddListener(OnSelected);
    }

    void OnSelected(SelectEnterEventArgs args)
    {
        if (PlanetInfoManager.Instance != null)
            PlanetInfoManager.Instance.ShowInfo(planetName);
    }
}