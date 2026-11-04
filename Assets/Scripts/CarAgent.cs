using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using TMPro;
using System.Collections.Generic;



public class CarAgent : Agent
{
    [SerializeField] private CheckpointManager checkpointManager;
    [SerializeField] private Transform spawnPosition;
    [Header("UI")]
    [SerializeField] private TMP_Text lapCountText;
    [SerializeField] private TMP_Text previousLapsText;
    [SerializeField] private TMP_Text lapTimeText;  // drag your LapTimeText here
    private float lapTime;
    private int lapCount = 0;
    private List<float> lapTimes = new List<float>();
    private CarDriver carDriver;
    private int nextCheckpointIndex;

    public override void Initialize()
    {
        carDriver = GetComponent<CarDriver>();
        nextCheckpointIndex = 0;
    }

    private void Update()
    {
        // 1) Increment the timer
        lapTime += Time.deltaTime;
        // 2) Update the on-screen text
        if (lapTimeText != null)
            lapTimeText.text = $"Lap Time: {lapTime:F2}";
    }

    public override void OnEpisodeBegin()
    {
        // Reset exactly on the start‐line (no random offset)
        transform.position = spawnPosition.position;
        transform.rotation = spawnPosition.rotation;
        carDriver.StopCompletely();
        nextCheckpointIndex = 0;

        // *** Reset the timer for the new lap ***
        lapTime = 0f;

        // Also update the live timer UI immediately:
        lapTimeText.text = $"Lap Time: {lapTime:F2}";

    }


    public override void CollectObservations(VectorSensor sensor)
    {
        // 1) Grab your spawned list along with its length
        var list = checkpointManager.spawnedCheckpoints;
        int total = (list == null) ? 0 : list.Count;

        // 2) Only index into it if our index is valid
        if (total > 0 && nextCheckpointIndex >= 0 && nextCheckpointIndex < total)
        {
            var nextCP = list[nextCheckpointIndex];
            Vector3 dir = (nextCP.position - transform.position).normalized;
            sensor.AddObservation(Vector3.Dot(transform.forward, dir));  // forward alignment
            sensor.AddObservation(Vector3.Dot(transform.right, dir));  // side alignment
        }
        else
        {
            // Fallback if something’s off
            sensor.AddObservation(0f);
            sensor.AddObservation(0f);
        }

        // 3) Always add your speed observation
        sensor.AddObservation(carDriver.GetSpeed());
    }



    public override void OnActionReceived(ActionBuffers actions)
    {
        float forwardAmount = 0f;
        float turnAmount = 0f;

        int forwardAction = actions.DiscreteActions[0];
        int turnAction = actions.DiscreteActions[1];

        // Forward/backward
        switch (forwardAction)
        {
            case 0: forwardAmount = 0f; break; // No input
            case 1: forwardAmount = 1f; break; // Forward
            case 2: forwardAmount = -1f; break; // Backward
        }

        // Turn left/right
        switch (turnAction)
        {
            case 0: turnAmount = 0f; break; // No turn
            case 1: turnAmount = 1f; break; // Turn right
            case 2: turnAmount = -1f; break; // Turn left
        }

        carDriver.SetInputs(forwardAmount, turnAmount);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActions = actionsOut.DiscreteActions;
        int forwardAction = 0;
        int turnAction = 0;

        if (Input.GetKey(KeyCode.UpArrow)) forwardAction = 1;
        else if (Input.GetKey(KeyCode.DownArrow)) forwardAction = 2;

        if (Input.GetKey(KeyCode.RightArrow)) turnAction = 1;
        else if (Input.GetKey(KeyCode.LeftArrow)) turnAction = 2;

        discreteActions[0] = forwardAction;
        discreteActions[1] = turnAction;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 0) Finish line: end lap
        if (other.CompareTag("FinishLine"))
        {
            // 1) Record this lap’s time
            lapTimes.Add(lapTime);
            lapCount++;

            // 2) Update the lap‐count UI
            lapCountText.text = $"No. of Laps: {lapCount}";

            // 3) Rebuild the previous‐laps list UI
            previousLapsText.text = "";
            for (int i = 0; i < lapTimes.Count; i++)
            {
                previousLapsText.text += $"Lap {i + 1}: {lapTimes[i]:F2}\n";
            }

            // 4) Give bonus, reset episode & timer
            AddReward(+5f);   // lap bonus
            EndEpisode();     // resets to OnEpisodeBegin()
            return;
        }

        // 1) Checkpoint logic (no episode end here)
        if (!other.CompareTag("Checkpoint")) return;

        var list = checkpointManager.spawnedCheckpoints;
        int total = list == null ? 0 : list.Count;
        if (total == 0 || nextCheckpointIndex < 0 || nextCheckpointIndex >= total)
            return;

        if (other.transform == list[nextCheckpointIndex])
        {
            AddReward(+1f);
            nextCheckpointIndex++;
        }
        else
        {
            AddReward(-1f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            AddReward(-0.5f);  // single penalty
            EndEpisode();      // restart on crash
        }
    }
}