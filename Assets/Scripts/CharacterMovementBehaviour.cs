using UnityEngine;
using System;

public class CharacterMovementBehaviour : MonoBehaviour
{
    const float epsilon = .05f;

    Vector2 velocity;
    internal Vector2 FacingDirection { get; private set; } = Vector2.right;

    [SerializeField, Range(1,5)] float speed;
    [SerializeField] SpriteRenderer spriteRenderer;

    void Reset()
    {
    }
    
    void Start()
    {
    }

    void FixedUpdate()
    {
        //Debug.Log($"facing direction: {facingDirection} ; onXGrid: {IsOnXGrid()} ; onYGrid: {IsOnYGrid()}");
        RotateTowardsFacingDirection();
        SnapToGrid(); // calling this every frame is pretty bad
        transform.Translate(velocity * Time.fixedDeltaTime);
    }

    internal void Move(Vector2 inputDirection)
    {
        if ((inputDirection == Vector2.up || inputDirection == Vector2.down) &&
            !IsOnYGrid())
        {
            MoveTowardsYGrid();
        }
        else if ((inputDirection == Vector2.right || inputDirection == Vector2.left) &&
                 !IsOnXGrid())
        {
            MoveTowardsXGrid();
        }
        else
        {
            velocity = inputDirection * speed;
            if (inputDirection != Vector2.zero) FacingDirection = inputDirection;
        }
    }

    void RotateTowardsFacingDirection()
    {
        if (FacingDirection.x < 0) spriteRenderer.flipX = true;
        else if (FacingDirection.x > 0) spriteRenderer.flipX = false;

        int dir = spriteRenderer.flipX ? -1 : 1;

        if (FacingDirection.y > 0)
            spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, 90 * dir);
        else if (FacingDirection.y < 0)
            spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, -90 * dir);
        else
            spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    bool IsOnYGrid()
    {
        return Math.Abs(Math.Abs(transform.position.x - (int)transform.position.x) - .5f) <= epsilon;
    }

    bool IsOnXGrid()
    {
        return Math.Abs(Math.Abs(transform.position.y - (int)transform.position.y) - .5f) <= epsilon;
    }

    void MoveInFacingDirection()
    {
        velocity = FacingDirection * speed;
    }

    void MoveTowardsYGrid()
    {
        Debug.Assert(FacingDirection.x != 0);
        MoveInFacingDirection();
    }

    void MoveTowardsXGrid()
    {
        Debug.Assert(FacingDirection.y != 0);
        MoveInFacingDirection();
    }

    void SnapToGrid()
    {
        if (FacingDirection.y != 0)
        {
            transform.position = new(
                (Math.Abs((int)transform.position.x) + .5f) * Math.Sign(transform.position.x),
                transform.position.y
            );
        }
        else
        {
            transform.position = new(
                transform.position.x,
                (Math.Abs((int)transform.position.y) + .5f) * Math.Sign(transform.position.y)
            );
        }
    }
}
