using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class GrabInfoToggle : MonoBehaviour
{
    public GameObject infoPanel;
    public InputActionProperty toggleAction;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab;
    private bool isGrabbed = false;
    private bool isPanelVisible = true;

    void Awake()
    {
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnEnable()
    {
        toggleAction.action.performed += TogglePanel;
        toggleAction.action.Enable();
    }

    void OnDisable()
    {
        toggleAction.action.performed -= TogglePanel;
        toggleAction.action.Disable();
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        infoPanel.SetActive(true);
        isPanelVisible = true;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
        infoPanel.SetActive(false);
    }

    void TogglePanel(InputAction.CallbackContext ctx)
    {
        if (!isGrabbed) return;

        isPanelVisible = !isPanelVisible;
        infoPanel.SetActive(isPanelVisible);
    }
}
