using UnityEngine;
using UnityEngine.AI;

public class Wanderer : MonoBehaviour
{
    public NavMeshAgent agent;
    public float wanderRange = 20f;
    public Transform centrePoint;

    [Header("Following Settings")]
    public float followDistance = 3.5f;
    public float followSpeed = 5f;     // fallback
    public float sideOffset = 1.2f;

    private Renderer wandererRenderer;
    private Color originalColor;

    private Transform currentLeader;
    public bool isFollowing = false;
    private int followerIndex = -1;

    private Rigidbody rb;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        wandererRenderer = GetComponent<Renderer>();

        if (wandererRenderer != null)
            originalColor = wandererRenderer.material.color;

        if (centrePoint == null)
            centrePoint = transform;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.mass = 1f;
            rb.linearDamping = 5f;
        }
    }

    void Update()
    {
        if (isFollowing && currentLeader != null)
        {
            Vector3 targetPosition = GetFormationPosition();
            agent.SetDestination(targetPosition);

            // === FIXED: Match leader speed so followers can keep up ===
            float leaderSpeed = GetLeaderSpeed();
            agent.speed = leaderSpeed > 0 ? leaderSpeed * 1.1f : followSpeed;

            // Damp velocity to reduce pushing / jiggling
            if (rb != null)
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.deltaTime * 8f);
        }
        else
        {
            if (agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                Vector3 point;
                if (RandomPoint(centrePoint.position, wanderRange, out point))
                {
                    agent.SetDestination(point);
                    agent.speed = 3.5f;
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetWanderer();
        }
    }

    private float GetLeaderSpeed()
    {
        if (currentLeader == null) return followSpeed;

        // Player leader
        PlayerController player = currentLeader.GetComponent<PlayerController>();
        if (player != null)
        {
            bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            return isRunning ? player.runSpeed : player.walkSpeed;
        }

        // Enemy leader
        EnemyAI enemy = currentLeader.GetComponent<EnemyAI>();
        if (enemy != null)
        {
            NavMeshAgent enemyAgent = currentLeader.GetComponent<NavMeshAgent>();
            if (enemyAgent != null && enemyAgent.isActiveAndEnabled)
                return enemyAgent.speed;

            return enemy.chaseSpeed; // fallback
        }

        return followSpeed;
    }

    Vector3 GetFormationPosition()
    {
        if (currentLeader == null) return transform.position;

        Vector3 forward = currentLeader.forward;
        Vector3 right = currentLeader.right;

        Vector3 basePos = currentLeader.position - forward * (followDistance * (followerIndex + 1));

        float side = (followerIndex % 2 == 0) ? 1f : -1f;
        Vector3 offset = right * side * sideOffset * Mathf.Ceil((followerIndex + 1) / 2f);

        Vector3 finalPos = basePos + offset;
        finalPos.y = currentLeader.position.y + 0.1f;

        return finalPos;
    }

    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 2.0f, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }
        result = Vector3.zero;
        return false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isFollowing) return;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyAI enemy = collision.gameObject.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                if (wandererRenderer != null)
                    wandererRenderer.material.color = enemy.enemyColor;

                currentLeader = collision.gameObject.transform;
                isFollowing = true;
                followerIndex = enemy.AddFollowerAndGetIndex(transform);
            }
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null && player.wandererPickupSound != null)
            {
                AudioSource playerAudio = player.GetComponent<AudioSource>();
                if (playerAudio != null)
                    playerAudio.PlayOneShot(player.wandererPickupSound);
                else
                    AudioSource.PlayClipAtPoint(player.wandererPickupSound, transform.position);
            }

            Renderer playerRenderer = collision.gameObject.GetComponent<Renderer>();
            if (playerRenderer != null && wandererRenderer != null)
                wandererRenderer.material.color = playerRenderer.material.color;

            currentLeader = collision.gameObject.transform;
            isFollowing = true;

            if (player != null)
                followerIndex = player.AddFollowerAndGetIndex(transform);
        }
    }

    private void ResetWanderer()
    {
        isFollowing = false;
        currentLeader = null;
        followerIndex = -1;
        if (wandererRenderer != null)
            wandererRenderer.material.color = originalColor;
    }
}