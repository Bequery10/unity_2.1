
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mouse_movements : MonoBehaviour
{
    [Header("Mouse Control Settings")]
    public float rotationSpeed = 100f;
    public float zoomSpeed = 2f;
    public float minZoom = 0.5f;
    public float maxZoom = 5f;

    private Vector3 lastMousePosition;
    private Vector3 initialScale;

    // Start is called before the first frame update
    void Start()
    {
        initialScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        HandleMouseInput();
    }

    void HandleMouseInput()
    {
        // Right-click drag for rotation
        if (Input.GetMouseButtonDown(1)) // Right mouse button pressed
        {
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(1)) // Right mouse button held
        {
            Vector3 mouseDelta = Input.mousePosition - lastMousePosition;
            
            // Rotate around Y-axis based on horizontal mouse movement
            transform.Rotate(Vector3.up, mouseDelta.x * rotationSpeed * Time.deltaTime, Space.World);
            
            // Rotate around X-axis based on vertical mouse movement
            transform.Rotate(Vector3.right, -mouseDelta.y * rotationSpeed * Time.deltaTime, Space.Self);
            
            lastMousePosition = Input.mousePosition;
        }

        // Mouse scroll for zoom (scale)
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            Vector3 newScale = transform.localScale + Vector3.one * scroll * zoomSpeed;
            
            // Clamp the scale between min and max values
            float scaleMultiplier = newScale.x / initialScale.x;
            scaleMultiplier = Mathf.Clamp(scaleMultiplier, minZoom, maxZoom);
            
            transform.localScale = initialScale * scaleMultiplier;
        }
    }
}