using UnityEngine;
using System.Collections;

public class RockBehaviour : MonoBehaviour
{
    private enum State { Static, Falling, Landed };
    
    Coroutine fallInstance = null;

    [SerializeField] float fallDelay = .5f;
    [SerializeField] float fallSpeed = 7f;

    State state = State.Static;

    void Start()
    {
    }

    void FixedUpdate()
    {
        switch (state)
        {
            case State.Static:
                StaticStateUpdate();
                break;
            case State.Falling:
                FallingStateUpdate();
                break;
            default:
                break;
        }
    }

    void StaticStateUpdate() {
        if (!LevelManager.instance.HasTerrainAtPos(transform.position + Vector3.down))
            Fall();
    }

    void FallingStateUpdate()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.fixedDeltaTime);
        if (LevelManager.instance.HasTerrainAtPos(transform.position + Vector3.down / 2f))
        {
            state = State.Landed;
            LevelManager.SnapToGrid(transform, snapY: true);
        }
    }

    void Fall()
    {
        fallInstance ??= StartCoroutine(FallRoutine());
    }

    IEnumerator FallRoutine()
    {
        yield return new WaitForSeconds(fallDelay);
        state = State.Falling;
    }

}
