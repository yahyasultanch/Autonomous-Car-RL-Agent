using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // We'll tag the car as Player.
        {
            Debug.Log("Checkpoint passed: " + gameObject.name);
        }
    }
}
