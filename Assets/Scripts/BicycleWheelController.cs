using UnityEngine;

public class BicycleWheelController : MonoBehaviour
{
    [Header("Objects")]
    public Transform driverObject;      // The smaller object you rotate manually
    public Transform drivenObject;      // The larger wheel object

    [Header("Gear Settings")]
    public float gearRatio = 0.2f;      // Driven speed = driver speed × gear ratio

    [Header("Physics Settings")]
    public float accelerationRate = 5f;  // How quickly wheel speeds up
    public float decelerationRate = 2f;  // How quickly wheel slows down when coasting
    public float minimumSpeed = 0.1f;    // Speed threshold to stop completely
    public float inputThreshold = 1f;    // Minimum driver RPM to be considered "active"

    [Header("Smoothing")]
    public float speedSmoothingRate = 3f; // Smooths out jittery input

    // Internal state
    private float previousDriverRotation;
    private float driverRPM;
    private float smoothedDriverRPM;
    private float targetWheelSpeed;
    private float currentWheelSpeed;
    private float drivenRotationX;
    private bool isDriverActive;

    // State enum for clarity
    private enum WheelState { Accelerating, Coasting, Stopped }
    private WheelState currentState = WheelState.Stopped;

    public LevelManager levelManager;

    void Start()
    {
        if (driverObject != null)
            previousDriverRotation = driverObject.eulerAngles.x;
    }

    void Update()
    {
        if (driverObject == null || drivenObject == null) return;

        CalculateDriverSpeed();
        DetermineWheelState();
        UpdateWheelSpeed();
        ApplyWheelRotation();

        // Debug info (remove in production)
        DebugInfo();
    }

    void CalculateDriverSpeed()
    {
        float currentDriverRotation = driverObject.eulerAngles.x;

        // Handle 360-degree wrapping
        float rotationDelta = Mathf.DeltaAngle(previousDriverRotation, currentDriverRotation);

        // Convert to RPM
        float degreesPerSecond = rotationDelta / Time.deltaTime;
        driverRPM = Mathf.Abs((degreesPerSecond / 360f) * 60f);

        // Smooth the driver RPM to reduce jitter
        smoothedDriverRPM = Mathf.Lerp(smoothedDriverRPM, driverRPM, Time.deltaTime * speedSmoothingRate);

        previousDriverRotation = currentDriverRotation;
    }

    void DetermineWheelState()
    {
        // Check if driver is actively being rotated
        isDriverActive = smoothedDriverRPM > inputThreshold;

        // Calculate target speed for the driven wheel
        targetWheelSpeed = smoothedDriverRPM * gearRatio;

        // Determine current state
        if (isDriverActive)
        {
            currentState = WheelState.Accelerating;
        }
        else if (currentWheelSpeed > minimumSpeed)
        {
            currentState = WheelState.Coasting;
        }
        else
        {
            currentState = WheelState.Stopped;
        }
    }

    void UpdateWheelSpeed()
    {
        switch (currentState)
        {
            case WheelState.Accelerating:
                // Accelerate toward target speed
                currentWheelSpeed = Mathf.Lerp(currentWheelSpeed, targetWheelSpeed,
                                             Time.deltaTime * accelerationRate);
                break;

            case WheelState.Coasting:
                // Gradually decelerate
                currentWheelSpeed = Mathf.Lerp(currentWheelSpeed, 0f,
                                             Time.deltaTime * decelerationRate);
                break;

            case WheelState.Stopped:
                // Come to complete stop
                currentWheelSpeed = 0f;
                break;
        }
    }

    void ApplyWheelRotation()
    {
        // Convert wheel speed (RPM) to degrees per second
        float degreesPerSecond = (currentWheelSpeed / 60f) * 360f;

        // Apply rotation to driven object
        drivenRotationX += degreesPerSecond * Time.deltaTime;
        drivenObject.rotation = Quaternion.Euler(-drivenRotationX, 0, 0);

        //Debug.Log(degreesPerSecond);

        levelManager.distanceTravelled += degreesPerSecond / 5000f;

    }

    void DebugInfo()
    {
        // Optional debug output (remove in production)
        //if (Input.GetKey(KeyCode.Space))
        //{
           // Debug.Log($"State: {currentState} | Driver RPM: {smoothedDriverRPM:F1} | Wheel Speed: {currentWheelSpeed:F1}");
       // }
    }

    // Public methods for external access
    public float GetWheelSpeed() => currentWheelSpeed;
    public float GetDriverRPM() => smoothedDriverRPM;
    public bool IsWheelMoving() => currentWheelSpeed > minimumSpeed;
    //public WheelState GetCurrentState() => currentState;
}