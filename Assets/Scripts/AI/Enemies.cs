using UnityEngine;
using UnityEngine.AI;

public abstract class Enemies : MonoBehaviour
{
    public HealthAI healthAI;
    public NavMeshAgent agent;
    private void OnEnable()
    {
        healthAI = GetComponent<HealthAI>();
        agent = GetComponent<NavMeshAgent>();
    }

}
