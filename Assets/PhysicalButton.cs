using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PhysicalButton : MonoBehaviour
{
    public enum ButtonType { Pause, Reset }
    public ButtonType buttonType;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactable;

    void Start()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OnPressed);
            Debug.Log("PhysicalButton iniciado: " + gameObject.name);
        }
        else
        {
            Debug.LogError("XRSimpleInteractable não encontrado em: " + gameObject.name);
        }
    }

    void OnPressed(SelectEnterEventArgs args)
    {
        Debug.Log("Botao pressionado: " + gameObject.name);
        
        if (OrbitController.Instance == null)
        {
            Debug.LogError("OrbitController.Instance é null!");
            return;
        }

        if (buttonType == ButtonType.Pause)
            OrbitController.Instance.TogglePause();
        else
            OrbitController.Instance.ResetOrbits();
    }
}