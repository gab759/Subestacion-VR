using UnityEngine;
using UnityEngine.XR;

public class VRInputHandler : MonoBehaviour
{
    public PlayerManager playerManager;
    
    [Header("Testing (Keyboard)")]
    public bool useKeyboardForTesting = true;
    public KeyCode interactKey = KeyCode.E;
    
    void Update()
    {
        // Testing con teclado (quitar cuando uses VR real)
        if (useKeyboardForTesting && Input.GetKeyDown(interactKey))
        {
            playerManager?.TriggerInteraction();
            return;
        }
        
        // Detectar trigger del controller derecho
        if (GetTriggerPressed(XRNode.RightHand))
        {
            playerManager?.TriggerInteraction();
        }
        
        // Detectar trigger del controller izquierdo
        if (GetTriggerPressed(XRNode.LeftHand))
        {
            playerManager?.TriggerInteraction();
        }
    }
    
    bool GetTriggerPressed(XRNode hand)
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(hand);
        
        if (device.isValid)
        {
            bool triggerValue;
            if (device.TryGetFeatureValue(CommonUsages.triggerButton, out triggerValue))
            {
                return triggerValue;
            }
        }
        return false;
    }
}
