using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetRotator : MonoBehaviour
{
    public GameObject planetSphere;

    public PedalRPMCalculator pedalRPMCalculator;

    public float accelerationRate;

    public float currentVelocity;

    public float velocityMultiplier;


    private void Start()
    {
        pedalRPMCalculator = FindObjectOfType<PedalRPMCalculator>();
    }

    void Update()
        {
            float pedalRPM = pedalRPMCalculator.GetCurrentRPM();
            float targetVelocity = pedalRPM * velocityMultiplier;

            // Smoothly increase velocity
            currentVelocity = Mathf.Lerp(currentVelocity, targetVelocity, Time.deltaTime * accelerationRate);

        planetSphere.transform.rotation = Quaternion.Euler(planetSphere.transform.rotation.x + currentVelocity, 0, 0);
    }    
}
