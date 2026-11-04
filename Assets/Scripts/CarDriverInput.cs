using UnityEngine;

public class CarDriverInput : MonoBehaviour
{
    private CarDriver carDriver;

    private void Awake()
    {
        carDriver = GetComponent<CarDriver>();
    }

    private void Update()
    {
        float forwardAmount = 0f;
        float turnAmount = 0f;

        if (Input.GetKey(KeyCode.UpArrow))
            forwardAmount = 1f;
        else if (Input.GetKey(KeyCode.DownArrow))
            forwardAmount = -1f;

        if (Input.GetKey(KeyCode.LeftArrow))
            turnAmount = -1f;
        else if (Input.GetKey(KeyCode.RightArrow))
            turnAmount = 1f;

        carDriver.SetInputs(forwardAmount, turnAmount);
    }
}
