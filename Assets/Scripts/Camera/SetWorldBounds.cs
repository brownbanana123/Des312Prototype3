using UnityEngine;
using UnityEngine.Tilemaps;

public class SetWorldBounds : MonoBehaviour
{
    private void Awake()
    {
        var bounds = GetComponent<TilemapRenderer>().bounds;
        Globals.WorldBounds = bounds;
    }
}
