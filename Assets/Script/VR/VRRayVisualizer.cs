using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class VRRayVisualizer : MonoBehaviour
{
    public Transform handController;
    public float rayLength = 5f;
    public Color rayColor = Color.cyan;
    public float rayWidth = 0.01f;
    
    private LineRenderer lineRenderer;
    
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = rayWidth;
        lineRenderer.endWidth = rayWidth;
        
        // Crear material si no existe
        if (lineRenderer.material == null || lineRenderer.material.shader.name == "Standard")
        {
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }
        
        lineRenderer.startColor = rayColor;
        lineRenderer.endColor = rayColor;
        lineRenderer.positionCount = 2;
    }
    
    void Update()
    {
        if (handController != null && lineRenderer != null)
        {
            lineRenderer.SetPosition(0, handController.position);
            lineRenderer.SetPosition(1, handController.position + handController.forward * rayLength);
        }
    }
}
