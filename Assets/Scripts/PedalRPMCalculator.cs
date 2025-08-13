using UnityEngine;

public class PedalRPMCalculator : MonoBehaviour
{
    [Header("RPM Calculation")]
    public int totalTriggers = 4; // Your 4 spheres
    public float smoothingFactor = 0.1f;

    private int currentTriggerIndex = 0;
    private float lastRevolutionTime;
    public float currentRPM = 0f;
    private float smoothedRPM = 0f;

    public float GetCurrentRPM() => smoothedRPM;

    // Call this from each trigger sphere
    public void OnTriggerHit(int triggerID)
    {
        // Check if this is the next expected trigger in sequence
        if (triggerID == (currentTriggerIndex + 1) % totalTriggers)
        {
            currentTriggerIndex = triggerID;

            // Complete revolution detected
            if (currentTriggerIndex == 0)
            {
                CalculateRPM();
            }
        }
    }

    //private void Update()
    //{
    //    CalculateRPM() ;
    //}

    public void CalculateRPM()
    {
        float currentTime = Time.time;

        if (lastRevolutionTime > 0)
        {
            float timeBetweenRevolutions = currentTime - lastRevolutionTime;
            currentRPM = 60f / timeBetweenRevolutions; // Convert to per minute

            // Smooth the RPM value
            smoothedRPM = Mathf.Lerp(smoothedRPM, currentRPM, smoothingFactor);
        }

        Debug.Log("Pedal RPM = " + smoothedRPM);

        lastRevolutionTime = currentTime;
    }
}