using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SpeedAdjuster : MonoBehaviour
{
    [Tooltip("The CarDriver component to drive")]
    public CarDriver carDriver;

    [Tooltip("How much faster the turn speed is relative to move speed")]
    public float turnSpeedMultiplier = 10f;

    Slider _slider;

    void Awake()
    {
        _slider = GetComponent<Slider>();
        // Set slider to match car's starting moveSpeed
        _slider.minValue = 5f;
        _slider.maxValue = 50f;
        _slider.value = carDriver != null ? carDriver.moveSpeed : _slider.value;
        _slider.onValueChanged.AddListener(OnSliderChanged);
    }

    void OnDestroy()
    {
        _slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    void OnSliderChanged(float newMoveSpeed)
    {
        if (carDriver == null) return;
        carDriver.SetSpeedMax(newMoveSpeed);
        carDriver.SetTurnSpeedMax(newMoveSpeed * turnSpeedMultiplier);
    }
}
