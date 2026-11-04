using UnityEngine;

public class CarDriver : MonoBehaviour
{
    private Rigidbody carRigidbody;

    [Header("Car Settings")]
    public float moveSpeed = 10f;
    public float turnSpeed = 100f;

    private float forwardAmount = 0f;
    private float turnAmount = 0f;

    private void Awake()
    {
        carRigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector3 moveDirection = transform.forward * forwardAmount * moveSpeed;
        carRigidbody.MovePosition(carRigidbody.position + moveDirection * Time.fixedDeltaTime);

        Quaternion turnRotation = Quaternion.Euler(0f, turnAmount * turnSpeed * Time.fixedDeltaTime, 0f);
        carRigidbody.MoveRotation(carRigidbody.rotation * turnRotation);

        // Add a constant downward force to simulate gravity push (anti-flipping)
        carRigidbody.AddForce(-transform.up * 10f, ForceMode.Force);
    }


    private void OnCollisionEnter(Collision collision)
    {
        // Later for ML-Agents collision penalties
    }

    public void SetInputs(float forwardAmount, float turnAmount)
    {
        this.forwardAmount = forwardAmount;
        this.turnAmount = turnAmount;
    }

    public void ClearTurnSpeed()
    {
        turnAmount = 0f;
    }

    public float GetSpeed()
    {
        return carRigidbody.linearVelocity.magnitude;
    }

    public void SetSpeedMax(float speedMax)
    {
        moveSpeed = speedMax;
    }

    public void SetTurnSpeedMax(float turnSpeedMax)
    {
        turnSpeed = turnSpeedMax;
    }

    public void SetTurnSpeedAcceleration(float turnSpeedAcceleration)
    {
        // Not needed for now — advanced later
    }

    public void StopCompletely()
    {
        carRigidbody.linearVelocity = Vector3.zero;
        carRigidbody.angularVelocity = Vector3.zero;
    }

    public Vector3 GetRigidbodyVelocity()
    {
        return carRigidbody.linearVelocity;
    }
}
