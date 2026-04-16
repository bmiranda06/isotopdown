using UnityEngine;

public enum FacingDirection
{
    N,
    S,
    E,
    W,
    NE,
    NW,
    SE,
    SW
}

public sealed class PlayerAnim : MonoBehaviour
{
    [SerializeField] private FacingDirection currentFacing = FacingDirection.S;
    [SerializeField] private FacingDirection desiredFacing = FacingDirection.S;

    private Rigidbody2D rb;

    public FacingDirection CurrentFacing => currentFacing;
    public FacingDirection DesiredFacing => desiredFacing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        var velocity = rb.linearVelocity;
        // no direction == defaults to current facing, so don't update
        if (velocity == Vector2.zero)
        {
            return;
        }

        var facing = GetFacingDirection(velocity);
        desiredFacing = facing;
        currentFacing = facing;
    }

    private static FacingDirection GetFacingDirection(Vector2 direction)
    {
        // Atan2 returns the angle of any directional vector
        var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (angle < 0f)
        {
            // making sure the angle is between 0 and 360 degrees, since Atan2 can return negative angles
            angle += 360f;
        }

        // angle split between 8 directions. Each direction gets 45 degrees, so we can check which direction the angle falls into to determine the facing direction.

        if (angle >= 337.5f || angle < 22.5f)
        {
            return FacingDirection.E;
        }

        if (angle < 67.5f)
        {
            return FacingDirection.NE;
        }

        if (angle < 112.5f)
        {
            return FacingDirection.N;
        }

        if (angle < 157.5f)
        {
            return FacingDirection.NW;
        }

        if (angle < 202.5f)
        {
            return FacingDirection.W;
        }

        if (angle < 247.5f)
        {
            return FacingDirection.SW;
        }

        if (angle < 292.5f)
        {
            return FacingDirection.S;
        }

        // if angle is between 292.5 and 337.5, it's SE
        return FacingDirection.SE;
    }
}
