using UnityEngine;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.Tilemaps;
using System;

public partial class LevelManager : MonoBehaviour
{
    [AutoStaticsCleanup]
    internal static LevelManager instance;

    [SerializeField] PlayerController player;
    [SerializeField] Tilemap collisionMap;
    [SerializeField] Tilemap maskMap;
    [SerializeField] Collider2D dirtCollider;
    [SerializeField] Sprite dugTileMaskSprite;

    List<RockBehaviour> rocks = new();
    //    List<IEnemy> enemies = new();
    Tile dugTileMask;

    bool digging = false;
    const float epsilon = .05f;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(this.gameObject);
        
        dugTileMask = ScriptableObject.CreateInstance<Tile>();
        dugTileMask.sprite = dugTileMaskSprite;
    }

    void Start()
    {
    }

    void Update()
    {
        if (digging && PlayerTotallyInDirt())
            DigCellAtPlayer();
        
        if (PlayerShouldDig())
        {
            if (!digging) player.StartDigging();
            digging = true;
        }
        else
        {
            if (digging) player.StopDigging();
            digging = false;
        }
    }

    internal void RegisterRock(RockBehaviour rock) => rocks.Add(rock);

    internal void UnregisterRock(RockBehaviour rock) => rocks.Remove(rock);

    //    internal void RegisterEnemy(IEnemy enemy) => enemies.Add(enemy);

    //    internal void UnregisterEnemy(IEnemy enemy) => enemies.Remove(enemy);

    internal bool HasTerrainAtPos(Vector3 pos)
    {
        return collisionMap.HasTile(
            collisionMap.layoutGrid.WorldToCell(pos)
        );
    }

    internal static void SnapToGrid(Transform transform, bool snapX = true, bool snapY = true)
    {
        Vector3 p = transform.position;
        if (snapX)
            p.x = (Math.Abs((int)transform.position.x) + .5f) *
                Math.Sign(transform.position.x);
        if (snapY)
            p.y = (Math.Abs((int)transform.position.y) + .5f) *
                Math.Sign(transform.position.y);
        
        transform.position = p;
    }

    internal static bool IsOnYGrid(Transform transform) {
        return Math.Abs(Math.Abs(transform.position.x - (int)transform.position.x) - .5f) <= epsilon;
    }

    internal static bool IsOnXGrid(Transform transform) {
        return Math.Abs(Math.Abs(transform.position.y - (int)transform.position.y) - .5f) <= epsilon;
    }
    
    void DigCellAtPlayer()
    {
        Vector3 playerPos = player.gameObject.transform.position;
        Vector3Int tileAtPlayer = collisionMap.layoutGrid.WorldToCell(playerPos);
        Debug.Log(tileAtPlayer);

        collisionMap.SetTile(tileAtPlayer, null);
        UpdateMask(tileAtPlayer);
    }

    void UpdateMask(Vector3Int tile)
    {
        // TODO: set the correct cave mask for each surrounding tile

        maskMap.SetTile(tile, dugTileMask);
    }

    bool PlayerTotallyInDirt() {
        return player.IsWithin(dirtCollider);
    }

    bool PlayerShouldDig()
    {
        return player.IsLookingAt(dirtCollider);
    }
}
