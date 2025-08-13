using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetGravity : MonoBehaviour
{
    public Transform planet;
    public float gravity = 9.8f;
    public float alignSpeed = 5f;
    Rigidbody rb;

    void Awake() => rb = GetComponent<Rigidbody>();
    void FixedUpdate()
    {
        Vector3 direction = (planet.position - rb.position).normalized;
        rb.AddForce(direction * gravity, ForceMode.Acceleration);

        Quaternion target = Quaternion.FromToRotation(transform.up, -direction) * transform.rotation;
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, alignSpeed * Time.fixedDeltaTime));
    }
}
