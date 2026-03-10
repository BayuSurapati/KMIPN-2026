using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class M_GroundManager : MonoBehaviour
{
 public Transform player;
    public List<Transform> groundTiles = new List<Transform>();
    public float tileLength = 20f;

    void Update()
    {
        if (player == null || groundTiles.Count == 0) return;

        Transform firstTile = groundTiles[0];

        if (player.position.z - firstTile.position.z >= tileLength)
        {
            Transform lastTile = groundTiles[groundTiles.Count - 1];

            firstTile.position = new Vector3(
                firstTile.position.x,
                firstTile.position.y,
                lastTile.position.z + tileLength
            );

            groundTiles.RemoveAt(0);
            groundTiles.Add(firstTile);
        }
    }
}
