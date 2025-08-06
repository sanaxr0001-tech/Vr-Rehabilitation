using UnityEngine;

public class PedalInteractor : MonoBehaviour
{
    [Header("Interaction")]
    public bool isLeftPedal = true;
    public float snapDistance = 0.15f;

    private HandCrankController crankController;
    private bool isHandNear = false;

    void Start()
    {
        crankController = GetComponentInParent<HandCrankController>();
    }

    void Update()
    {
        CheckHandProximity();
    }

    void CheckHandProximity()
    {
        // Use Meta SDK to get hand positions
        // Check if hand is within snapDistance
        // Notify crankController of engagement
    }

    void OnTriggerEnter(Collider other)
    {
        // Handle hand collision detection
    }
}