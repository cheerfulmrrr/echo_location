using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Патрулирование")]
    public float patrolRadius = 15f;
    public float waitTime = 2f;

    private NavMeshAgent agent;
    private float waitTimer;
    private Vector3 targetPoint;
    private bool isInvestigating = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GetNewPatrolPoint();
    }

    void Update()
    {
        if (isInvestigating)
        {
            // Если добежали до места шума
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                waitTimer += Time.deltaTime;
                if (waitTimer >= waitTime)
                {
                    isInvestigating = false;
                    GetNewPatrolPoint();
                }
            }
            return;
        }

        // Обычное патрулирование
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                GetNewPatrolPoint();
            }
        }
    }

    // Этот метод теперь вызывается игроком напрямую и передает точные координаты игрока!
    public void HearScanDirectly(Vector3 targetPosition)
    {
        isInvestigating = true;
        waitTimer = 0f;

        // Даем агенту команду бежать в РЕАЛЬНУЮ точку игрока
        agent.SetDestination(targetPosition);

        Debug.Log($"Враг услышал скан напрямую! Бежит в точку: {targetPosition}");
    }

    private void GetNewPatrolPoint()
    {
        waitTimer = 0f;
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, patrolRadius, 1))
        {
            targetPoint = hit.position;
            agent.SetDestination(targetPoint);
        }
    }
}