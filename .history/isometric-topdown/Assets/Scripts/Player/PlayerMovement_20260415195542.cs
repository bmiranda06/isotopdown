using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerMovement : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private PlayerInputConfig playerInputConfig;

    [Header("Movement")]
    [SerializeField] private float maxSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;

    // Sharper acceleration when changing directions to make reversing feel more responsive without increasing top speed
    [SerializeField] private float reverseAccelerationMultiplier;
    [SerializeField] private float deadzone;

    // if velocity gets under a certain threshold, snap to zero to prevent slight drifting when trying to come to a stop.
    [SerializeField] private float stopSnapThreshold = 0.01f;

    // curves allow for more nuanced control over how input translates to movement, such as preserving analog magnitude or shaping acceleration response. For example, we can make low stick tilt feel very soft and high stick tilt feel very explosive without needing to change movement settings
    [SerializeField] private AnimationCurve inputMagnitudeCurve;

    // shapes how the character speeds up, constant acceleration is boring, we can use curves to make the character feel more responsive at the start of movement and more powerful at higher speeds, or vice versa.
    [SerializeField] private AnimationCurve accelerationCurve;

    // same as accel but for deccel, we can have the character brake harder at the start of a stop and softer as they get closer to zero, or the opposite for a more floaty feel.
    [SerializeField] private AnimationCurve decelerationCurve;

    private Rigidbody2D rb;
    private Vector2 currentVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        playerInputConfig.MoveAction.Enable();
    }

    private void OnDisable()
    {
        playerInputConfig.MoveAction.Disable();
        currentVelocity = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        DoMovement();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = currentVelocity;
    }

    private void Reset()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void DoMovement()
    {
        var rawMoveInput = playerInputConfig.MoveAction.ReadValue<Vector2>();
        var processedMoveInput = Vector2.zero;

        // if within deadzone range, ignore input
        var rawMagnitude = rawMoveInput.magnitude;
        if (rawMagnitude > deadzone)
        {
            // normalize the move input to get the direction
            var inputDirection = rawMoveInput / rawMagnitude;

            // remap the magnitude using the magnitude curve
            var remappedMagnitude = Mathf.InverseLerp(deadzone, 1f, rawMagnitude);
            remappedMagnitude = Mathf.Clamp01(inputMagnitudeCurve.Evaluate(remappedMagnitude));

            // scale the input direction by the remapped magnitude to get final input
            processedMoveInput = inputDirection * remappedMagnitude;
        }

        // screen-space input is already the move direction
        var targetVelocity = processedMoveInput * maxSpeed;

        // use current speed to drive the accel and decel curves
        var speedPercent = currentVelocity.magnitude / maxSpeed;
        var moveRate = deceleration * decelerationCurve.Evaluate(speedPercent);

        // speeding up should use the acceleration settings
        if (targetVelocity.magnitude > currentVelocity.magnitude)
        {
            moveRate = acceleration * accelerationCurve.Evaluate(speedPercent);
        }

        // reversing direction should feel snappier
        if (currentVelocity != Vector2.zero && targetVelocity != Vector2.zero && Vector2.Dot(currentVelocity, targetVelocity) < 0f)
        {
            moveRate = acceleration * reverseAccelerationMultiplier * accelerationCurve.Evaluate(speedPercent);
        }

        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, moveRate * Time.deltaTime);

        // if almost stopped, snap fully to zero
        if (targetVelocity == Vector2.zero && currentVelocity.sqrMagnitude <= stopSnapThreshold * stopSnapThreshold)
        {
            currentVelocity = Vector2.zero;
        }
    }
}
