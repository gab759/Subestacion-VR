using UnityEngine;

public class VRPlayerSetup : MonoBehaviour
{
    [Header("XR Components")]
    public Transform rightHandController;
    public Transform leftHandController;
    
    [Header("Player Manager")]
    public PlayerManager playerManager;
    
    void Start()
    {
        SetupPlayerManager();
    }
    
    void SetupPlayerManager()
    {
        if (playerManager != null)
        {
            playerManager.rightHandController = rightHandController;
            playerManager.leftHandController = leftHandController;
            playerManager.useVRMode = true;
        }
    }
}
           
