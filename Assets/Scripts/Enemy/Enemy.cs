using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class Enemy : MonoBehaviour
{
    [SerializeField] Transform target;
    NavMeshAgent agent;
    public float doorSpeedIncrease = 0.5f;
    public float enemyDesiredMaxSpeed = 5.5f;

     void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void Update()
    {
        agent.SetDestination(target.position);
    }

    public void SpeedIncrease() // used to make enemy faster as you progress in the level making it catch up faster caps at 5.5 as base speed is 4 so 3 increases and one per door 
    {
        Debug.Log("SPEED BEFORE" + agent.speed); //having trouble with increasing speed just isnt doing it
        agent.speed += doorSpeedIncrease;
        if (agent.speed > enemyDesiredMaxSpeed)
        {
            agent.speed = enemyDesiredMaxSpeed;
        }
        Debug.Log("SPEED AFTER" + agent.speed);
    }
}
