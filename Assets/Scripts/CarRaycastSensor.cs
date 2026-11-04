using UnityEngine;

public class CarRaycastSensor : MonoBehaviour
{
    public float rayDistance = 5f; // How far to detect walls
    public LayerMask wallLayer;    // Which layers to detect 

    void Update()
    {
        RaycastHit hit;

        // Forward Ray
        if (Physics.Raycast(transform.position, transform.forward, out hit, rayDistance, wallLayer))
        {
            Debug.Log("Wall detected in front!");
        }

        // Right Ray
        if (Physics.Raycast(transform.position, transform.right, out hit, rayDistance, wallLayer))
        {
            Debug.Log("Wall detected on right!");
        }

        // Left Ray
        if (Physics.Raycast(transform.position, -transform.right, out hit, rayDistance, wallLayer))
        {
            Debug.Log("Wall detected on left!");
        }

        // Forward-Right Diagonal
        if (Physics.Raycast(transform.position, (transform.forward + transform.right).normalized, out hit, rayDistance, wallLayer))
        {
            Debug.Log("Wall detected on front-right!");
        }

        // Forward-Left Diagonal
        if (Physics.Raycast(transform.position, (transform.forward - transform.right).normalized, out hit, rayDistance, wallLayer))
        {
            Debug.Log("Wall detected on front-left!");
        }
    }
}