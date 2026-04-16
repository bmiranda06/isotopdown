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


    // the isometric basis vectors define how screen-relative input maps to world space directions, allowing for flexible support of different isometric angles without hardcoding specific directional logic. By adjusting these vectors, the same input can drive movement along the correct axes for various isometric projections.
    [Header("Isometric Mapping")]
    [SerializeField] private Vector2 screenUpWorld;
    [SerializeField] private Vector2 screenRightWorld;

    private Rigidbody2D rb;
    private CapsuleCollider2D col;

    // move input is read raw then processed using the deadzone and magnitude curves before being used for movement, so we can have more control over how input translates to motion.
    private Vector2 rawMoveInput;
    private Vector2 processedMoveInput;
    private Vector2 desiredDirection;
    private Vector2 currentVelocity;
    private Vector2 targetVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();
    }

    private void OnEnable()
    {
        var moveAction = playerInputConfig = playerInputConfig.MoveAction;
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        // read and process the move inputs
        ProcessMoveInput();

        // build the isometric direction based off of the processed input and the isometric basis vectors
        BuildIsometricDirection();

        // apply accel and deccel, then snap to zero if we are under the stop threshold
        DoMovementUpdates();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    private void Reset()
    {
        // TODO: Apply recommended top-down Rigidbody2D defaults for a kinematic-style
        // controller once the actual setup behavior is defined.
    }

    private void ProcessMoveInput()
    {
        rawMoveInput = playerInputConfig.MoveAction.ReadValue<Vector2>();

        // if within deadzone range, ignore input
        var rawMagnitude = rawMoveInput.magnitude;
        if (rawMagnitude <= deadzone)
        {
            processedMoveInput = Vector2.zero;
            return;
        }

        // normalize the move input to get the direction
        var inputDirection = rawMoveInput / rawMagnitude;

        // remap the magnitude using the magnitude curve
        var remappedMagnitude = Mathf.Clamp01(inputMagnitudeCurve.Evaluate(remappedMagnitude));
        // scale the input direction by the remapped magnitude to get final input
        processedMoveInput = inputDirection * remappedMagnitude;
    }

    private void BuildIsometricDirection()
    {
        // TODO: Convert screen-relative input into an isometric world-space direction
        // using the serialized screen-up and screen-right basis vectors. 
        // Derive the desired target velocity from processed input, direction, and
        // movement speed settings without exceeding the intended movement cap.

    }

    private void DoMovementUpdates()
    {
        // TODO: Shape movement toward the target velocity using separate acceleration
        // and deceleration behavior, including sharper response during reversals.
        // Remove tiny leftover motion so releasing input later produces a crisp
        // stop instead of visible drift.
    }

    private void ApplyMovement()
    {
        // TODO: Apply the computed velocity to the Rigidbody2D using the final
        // movement approach chosen for the controller.
    }
}
