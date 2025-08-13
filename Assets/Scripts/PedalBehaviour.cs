using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PedalBehaviour : MonoBehaviour
{
    public Material green, black;

    public GameObject[] pedalSpheres;

    public int counter;

    private PedalRPMCalculator rpmCalculator;


    // Start is called before the first frame update
    void Start()
    {
        rpmCalculator = FindObjectOfType<PedalRPMCalculator>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Sphere")
        {
            Debug.Log("Collision detected");

            pedalSpheres[counter].GetComponent<MeshRenderer>().material = black;

            if(counter == 3)
            {
                counter = 0;
            }
            else
            {
                counter++;

            }

            pedalSpheres[counter].GetComponent<MeshRenderer>().material = green;

            rpmCalculator.CalculateRPM();


        }
    }

    public void SetMotion()
    {

    }
}
