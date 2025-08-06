using UnityEngine;

public class HandCrankController : MonoBehaviour
{
    [Header("Crank Settings")]
    public float crankRadius = 0.3f;
    public float rotationSpeed = 50f;
    public Transform leftPedal;
    public Transform rightPedal;

    [Header("Hand Tracking")]
    public float pedalGrabDistance = 0.1f;

    private bool leftHandEngaged = false;
    private bool rightHandEngaged = false;
    private float currentCrankAngle = 0f;

    void Update()
    {
        CheckHandEngagement();
        UpdateCrankRotation();
        UpdatePedalPositions();
    }

    void CheckHandEngagement()
    {
        // Check if hands are near pedals
        // Set leftHandEngaged/rightHandEngaged flags
    }

    void UpdateCrankRotation()
    {
        // Calculate rotation based on engaged hands
        // Apply rotation to entire crank assembly
    }

    void UpdatePedalPositions()
    {
        // Position pedals on circular path
        Vector3 leftPos = new Vector3(
            Mathf.Cos(currentCrankAngle) * crankRadius,
            0,
            Mathf.Sin(currentCrankAngle) * crankRadius
        );

        Vector3 rightPos = new Vector3(
            Mathf.Cos(currentCrankAngle + Mathf.PI) * crankRadius,
            0,
            Mathf.Sin(currentCrankAngle + Mathf.PI) * crankRadius
        );

        leftPedal.localPosition = leftPos;
        rightPedal.localPosition = rightPos;
    }
}