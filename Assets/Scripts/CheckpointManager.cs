// using UnityEngine;

// public class CheckpointManager : MonoBehaviour
// {
//     public GameObject checkpointPrefab;
//     public Transform[] checkpointPositions;   // <-- VERY IMPORTANT: [] ARRAY!

//     private void Start()
//     {
//         if (checkpointPositions == null || checkpointPositions.Length == 0)
//         {
//             Debug.LogError("Checkpoint Positions not assigned!");
//             return;
//         }

//         foreach (Transform checkpointPosition in checkpointPositions)
//         {
//             Instantiate(checkpointPrefab, checkpointPosition.position, checkpointPosition.rotation, transform);
//         }
//     }
// }


using UnityEngine;
using System.Collections.Generic;

public class CheckpointManager : MonoBehaviour
{
    public GameObject checkpointPrefab;
    public Transform[] checkpointPositions; 

    [HideInInspector]
    public List<Transform> spawnedCheckpoints = new List<Transform>();

    private void Start()
    {
        if (checkpointPositions == null || checkpointPositions.Length == 0)
        {
            Debug.LogError("Please assign your marker Transforms in checkpointPositions!");
            return;
        }

        // Instantiate clones AND remember their Transforms
        foreach (Transform marker in checkpointPositions)
        {
            var clone = Instantiate(checkpointPrefab,
                                    marker.position,
                                    marker.rotation,
                                    transform);
            spawnedCheckpoints.Add(clone.transform);
        }
    }
}
