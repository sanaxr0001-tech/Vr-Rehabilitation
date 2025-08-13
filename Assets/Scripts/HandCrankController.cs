
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandCrankController : MonoBehaviour
{
    [Header("Crank Settings")]
    public float crankRadius = 0.3f;
    public float baseSpeed = 2f;
    public Transform leftPedal;
    public Transform rightPedal;

    [Header("Hand Tracking")]
    public float pedalGrabDistance = 0.1f;

    private bool leftHandEngaged = false;
    private bool rightHandEngaged = false;

    private float currentCrankAngle = 0f;
    private float rpm = 0f;

    void Update()
    {
        CheckHandEngagement();       // Detect hand proximity (simulated)
        UpdateCrankRotation();       // Rotate crank and calculate RPM
        UpdatePedalPositions();      // Position pedals in a circular motion
    }

    // Simulate hand engagement (for now always ON — replace with real logic later)
    void CheckHandEngagement()
    {
        // Simulate that both hands are engaged (ideal for testing)
        leftHandEngaged = true;
        rightHandEngaged = true;
    }

    void UpdateCrankRotation()
    {
        if (leftHandEngaged || rightHandEngaged)
        {
            float crankAngleDelta = baseSpeed * Random.Range(0.8f, 1.2f) * Time.deltaTime;
            currentCrankAngle += crankAngleDelta;

            // Calculate RPM
            float revolutions = crankAngleDelta / (2 * Mathf.PI);
            rpm = revolutions * 60f;
        }
        else
        {
            // Smoothly slow down RPM when not pedaling
            rpm = Mathf.Lerp(rpm, 0f, Time.deltaTime * 3f);
        }
    }

    void UpdatePedalPositions()
    {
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

    // Called by external scripts like PlanetRotator
    public float GetRPM()
    {
        return rpm;
    }

    // Optional method used by PedalInteractor (if you implement proximity detection)
    public void SetPedalEngaged(bool isLeft, bool engaged)
    {
        if (isLeft) leftHandEngaged = engaged;
        else rightHandEngaged = engaged;
    }
}
