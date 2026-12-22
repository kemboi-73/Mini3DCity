using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Car3D : MonoBehaviour
{
    public float acceleration = 25000f;
    public float turnSpeed = 90f;
    public float maxSpeed = 20f;
    [Range(0f, 1f)] public float sidewaysGrip = 0.9f;

    Rigidbody rb;
    float throttle, steer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f); // lower center = harder to flip
        rb.linearDamping = 0.5f;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        throttle = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        steer    = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
    }

    void FixedUpdate()
    {
        // Forward / backward
        if (rb.linearVelocity.magnitude < maxSpeed || throttle < 0)
            rb.AddForce(transform.forward * throttle * acceleration);

        // Steering only works while moving, and flips when reversing
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 4f);
        float direction = forwardSpeed >= 0 ? 1f : -1f;
        float turn = steer * turnSpeed * speedFactor * direction * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));

        // Cancel most sideways sliding so it feels like a car
        Vector3 vel = rb.linearVelocity;
        Vector3 sideVel = transform.right * Vector3.Dot(vel, transform.right);
        rb.linearVelocity = vel - sideVel * (1f - sidewaysGrip);
    }
}