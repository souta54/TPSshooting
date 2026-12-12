using UnityEngine;
using UnityEngine.AI;

public class Enemi : MonoBehaviour
{
    [Header("待機　or　巡回")]
    [SerializeField] public bool isPatrol = false;
    [Header("巡回--範囲")]
    [SerializeField] public float patrolRange = 5f;
    [Header("巡回ーー速度")]
    [SerializeField] public float patrolSpeed = 2f;
    [Header("発見")]
    [SerializeField] public float detectionSpeed = 0f;
    [Header("追跡")]
    [SerializeField] public float chaseSpeed = 5f;
    [Header("攻撃--歩くスピード")]
    [SerializeField] public float attackSpeed = 1f;
    [Header("攻撃ーー速度")]
    [SerializeField] public float attackRate = 1f;
    [Header("攻撃対象")]
    [SerializeField] public GameObject target;
    [Header("索敵範囲")]
    [SerializeField] public float detectionRange = 10f;
    [Header("攻撃範囲")]
    [SerializeField] public float attackRange = 8f;
    private NavMeshAgent agent;
    public float destance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (isPatrol == true)
        {
            agent.speed = patrolSpeed;
        }
        if(isPatrol == false)
        {
            agent.speed = 0f;
        }

    }

    // Update is called once per frame
    void Update()
    {
        destance = Vector3.Distance(target.transform.position, transform.position);
        if (destance <= attackRange)
        {
            agent.speed = attackSpeed;
            transform.LookAt(target.transform.position);
        }
        else if(destance <= detectionRange)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(target.transform.position);
        }
        else
        {
            if (isPatrol == true)
            {
                agent.speed = patrolSpeed;
            }
            if (isPatrol == false)
            {
                agent.speed = 0f;
                agent.SetDestination(transform.position);
            }
        }

    }
}
