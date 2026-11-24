using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemy;
    public Transform[] spawnPoints;
    public int spawnNumber;

    public void EnemySpawnpoint()
    {
        spawnNumber = Random.Range(0, spawnPoints.Length);
        enemy.transform.position = spawnPoints[spawnNumber].position;
    }
}
