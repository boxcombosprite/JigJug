using UnityEngine;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.Tilemaps;

public partial class LevelManager : MonoBehaviour
{
    [AutoStaticsCleanup]
    internal static LevelManager instance;

    [SerializeField] PlayerController player;
    [SerializeField] Tilemap collisionMap;
    [SerializeField] Tilemap maskMap;
    [SerializeField] Collider2D dirtCollider;
    [SerializeField] Sprite dugTileMaskSprite;

    Tile dugTileMask;

    bool digging = false;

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
        Debug.Log("updated tile apparently");
    }

    bool PlayerTotallyInDirt() {
        return player.IsWithin(dirtCollider);
    }

    bool PlayerShouldDig()
    {
        return player.IsLookingAt(dirtCollider);
    }
}
