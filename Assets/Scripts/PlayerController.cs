using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

[
 RequireComponent(typeof(PlayerInput)),
 RequireComponent(typeof(CharacterMovementBehaviour)),
 RequireComponent(typeof(Collider2D))
]
public class PlayerController : MonoBehaviour
{
    [SerializeField] CharacterMovementBehaviour movement;
    [SerializeField] Collider2D collider;

    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Sprite normalSprite;
    [SerializeField] Sprite diggingSprite;

    readonly List<Vector2> inputs = new();

    Vector2 inputDirection = Vector2.zero;

    internal bool IsLookingAt(Collider2D other)
    {
        Debug.DrawRay(transform.position, movement.FacingDirection * .5f, Color.red);
        //        RaycastHit2D hit = Physics2D.Raycast(transform.position, movement.FacingDirection, .5f, 1 << other.gameObject.layer);
        //        return hit.collider == other;
        return other.OverlapPoint((Vector2)transform.position + movement.FacingDirection / 2f);
    }

    internal bool IsWithin(Collider2D other)
    {
        // ts pretty jank but whatever
        Vector2 offset = movement.FacingDirection / 2f * .9f;
        return
            other.OverlapPoint((Vector2)transform.position - offset) &&
            other.OverlapPoint((Vector2)transform.position + offset);
    }

    void Reset()
    {
        movement = GetComponent<CharacterMovementBehaviour>();
        collider = GetComponent<Collider2D>();
    }

    void Awake()
    {
        spriteRenderer.sprite = normalSprite;
    }

    void Update()
    {
        movement.Move(inputDirection);
    }

    internal void StartDigging()
    {
        spriteRenderer.sprite = diggingSprite;
    }

    internal void StopDigging()
    {
        spriteRenderer.sprite = normalSprite;
    }

    #region Input

    void HandleInput(Vector2 dir, bool state)
    {
        if (state) inputs.Add(dir);
        else inputs.Remove(dir);

        Vector2 last = inputs.FindLast((x) => !inputs.Contains(-x));
        if (last != null) inputDirection = last;
        else inputDirection = Vector2.zero;

        //        Debug.Log(inputDirection);
    }

    public void onUpInput(InputAction.CallbackContext ctx)
    {

        if (ctx.performed) HandleInput(Vector2.up, true);
        else if (ctx.canceled) HandleInput(Vector2.up, false);
    }

    public void onDownInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) HandleInput(Vector2.down, true);
        else if (ctx.canceled) HandleInput(Vector2.down, false);
    }

    public void onLeftInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) HandleInput(Vector2.left, true);
        else if (ctx.canceled) HandleInput(Vector2.left, false);
    }

    public void onRightInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) HandleInput(Vector2.right, true);
        else if (ctx.canceled) HandleInput(Vector2.right, false);
    }

    public void onAttack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) Debug.Log("attack performed");
        else if (ctx.canceled) Debug.Log("attack canceled");
    }

    #endregion
}
