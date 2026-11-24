using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemy;
    public Transform[] spawnPoints;
    public int spawnNumber;

    public void EnemySpawnpoint() //randomly pick a spawn between the array of spawns selected
    {
        spawnNumber = Random.Range(0, spawnPoints.Length);
        enemy.transform.position = spawnPoints[spawnNumber].position;
    }
}
