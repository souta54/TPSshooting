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
    [SerializeField] public float attackRate = 0f;
    [Header("攻撃対象")]
    [SerializeField] public GameObject target;
    [Header("索敵範囲")]
    [SerializeField] public float detectionRange = 10f;
    [Header("攻撃範囲")]
    [SerializeField] public float attackRange = 8f;
    private NavMeshAgent agent;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    public float destance;
    private float nextFireTime = 0f;
    private Animator anim;
    private float waitTimer = 0f;
    [SerializeField] private float patrolWaitTime = 2f;
    [Header("SE（効果音）")]
    [SerializeField] private AudioClip shootSE; // 鳴らしたい音声ファイルを入れる枠
    private AudioSource audioSource;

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
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        destance = Vector3.Distance(target.transform.position, transform.position);
        if (destance <= attackRange && CanSeePlayer())
        {
            agent.speed = attackSpeed;
            transform.LookAt(target.transform.position);
            if(Time.time >= nextFireTime)
            {
                Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

                if (shootSE != null && audioSource != null)
                {
                    audioSource.PlayOneShot(shootSE);
                }

                nextFireTime = Time.time + attackRate;
            }
            anim.SetBool("IsShooting", true);
        }
        else if(destance <= detectionRange && CanSeePlayer())
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(target.transform.position);
            anim.SetBool("IsShooting", false);


        }
        else
        {
            anim.SetBool("IsShooting", false);

            if (isPatrol == true)
            {
                if (!agent.pathPending && agent.remainingDistance <= 0.5f)
                {
                    waitTimer += Time.deltaTime;
                    if (waitTimer >= patrolWaitTime)
                    {
                        waitTimer = 0f;

                        // onUnitSphere を使って「今いる場所からしっかり離れた位置」を選ぶ
                        Vector3 randomDir = Random.onUnitSphere * patrolRange;
                        randomDir.y = 0f; // 高さは変えない
                        Vector3 cv = transform.position + randomDir;

                        NavMeshHit hit;
                        if (NavMesh.SamplePosition(cv, out hit, patrolRange, NavMesh.AllAreas))
                        {
                            agent.SetDestination(hit.position);
                            Debug.Log("次の目的地:" + hit.position);
                        }
                        agent.speed = patrolSpeed;
                    }
                }
            }
            if (isPatrol == false)
            {
                agent.speed = 0f;
                agent.SetDestination(transform.position);
            }
        }
        anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    bool CanSeePlayer()
    {
        Vector3 direction = target.transform.position - firePoint.position;
        Ray ray = new Ray(firePoint.position, direction);
        if(Physics.Raycast(ray, out RaycastHit hit, detectionRange))
        {
            if(hit.collider.gameObject == target)
            {
                return true;
            }
        }
        return false;
    }
}
