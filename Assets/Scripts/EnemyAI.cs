using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public float wanderRange = 25f;
    public Transform centrePoint;

    [Header("Vision Settings")]
    public float visionRange = 30f;
    public float visionAngle = 120f;
    public LayerMask obstacleMask;

    [Header("Movement Settings")]
    public float chaseSpeed = 6f;
    public float wanderSpeed = 3.5f;
    public float fleeSpeed = 7.5f;

    [Header("Flee Settings")]
    public float fleeDistance = 18f;

    [Header("Team/Color")]
    public Color enemyColor = Color.red;

    private Renderer enemyRenderer;
    private List<Transform> followers = new List<Transform>();

    private PlayerController playerController;
    private LeaderNameDisplay nameDisplay;

    void Start()
    {
        nameDisplay = GetComponent<LeaderNameDisplay>();
        agent = GetComponent<NavMeshAgent>();
        enemyRenderer = GetComponent<Renderer>();

        if (nameDisplay == null)
            nameDisplay = gameObject.AddComponent<LeaderNameDisplay>();

        if (enemyRenderer != null)
            enemyRenderer.material.color = enemyColor;

        if (centrePoint == null)
            centrePoint = transform;

        agent.speed = wanderSpeed;
        nameDisplay.SetLeaderName("Player Hero");

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            playerController = playerObj.GetComponent<PlayerController>();
    }

    void Update()
    {
        int myFollowers = followers.Count;
        int playerFollowers = playerController != null ? playerController.GetFollowerCount() : 0;

        // Priority 1: Catch nearby free Wanderers
        Transform nearbyFreeWanderer = FindNearestFreeWandererInRange();
        if (nearbyFreeWanderer != null && CanSeeWanderer(nearbyFreeWanderer))
        {
            ChaseWanderer(nearbyFreeWanderer);
            return;
        }

        // Priority 2: Flee if Player has more followers and is close
        if (playerFollowers > myFollowers && IsPlayerNearby())
        {
            FleeFromPlayer();
            return;
        }

        // Priority 3: Chase Player if we have more
        if (myFollowers > playerFollowers)
        {
            ChasePlayer();
            return;
        }

        // Default wandering
        if (agent.remainingDistance <= agent.stoppingDistance + 0.5f)
        {
            Vector3 point;
            if (RandomPoint(centrePoint.position, wanderRange, out point))
            {
                agent.SetDestination(point);
                agent.speed = wanderSpeed;
            }
        }
    }

    // ====================== FREE-FOR-ALL COLLISION ======================
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                ResolveLeaderBattle(player, null);
            }
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyAI otherEnemy = collision.gameObject.GetComponent<EnemyAI>();
            if (otherEnemy != null && otherEnemy != this)
            {
                ResolveLeaderBattle(null, otherEnemy);
            }
        }
    }

    private void ResolveLeaderBattle(PlayerController player, EnemyAI otherEnemy)
    {
        int myCount = followers.Count;
        int opponentCount = player != null ? player.GetFollowerCount() : otherEnemy.GetFollowerCount();

        if (myCount < opponentCount)
        {
            // This enemy loses → destroy self + all followers
            DestroyAllFollowers();
            DestroyEnemy();
        }
        else if (opponentCount < myCount)
        {
            // Opponent loses
            if (player != null)
            {
                player.DestroyAllFollowers();
                Destroy(player.gameObject);
            }
            else
            {
                otherEnemy.DestroyAllFollowers();
                otherEnemy.DestroyEnemy();
            }
        }
        // Equal = nothing happens
    }

    // ====================== DESTROY FOLLOWERS ======================
    public void DestroyAllFollowers()
    {
        foreach (Transform follower in followers)
        {
            if (follower != null)
                Destroy(follower.gameObject);
        }
        followers.Clear();
    }

    public void DestroyEnemy()
    {
        // Clean up name display immediately
        if (nameDisplay != null)
        {
            Destroy(nameDisplay);
        }

        // Notify TeamFollowerDisplay to refresh (updated for new Unity API)
        TeamFollowerDisplay display = FindFirstObjectByType<TeamFollowerDisplay>();
        if (display != null)
        {
            display.RegisterEnemy(null); // This will clean up the list
        }

        Destroy(gameObject);
    }

    // ====================== OTHER METHODS ======================
    bool IsPlayerNearby()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) return false;
        return Vector3.Distance(transform.position, playerObj.transform.position) <= fleeDistance;
    }

    void FleeFromPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) return;

        Vector3 dirAway = (transform.position - playerObj.transform.position).normalized;
        Vector3 fleeTarget = transform.position + dirAway * wanderRange * 1.8f;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(fleeTarget, out hit, wanderRange * 1.5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            agent.speed = fleeSpeed;
        }
    }

    void ChasePlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            agent.SetDestination(playerObj.transform.position);
            agent.speed = chaseSpeed;
        }
    }

    void ChaseWanderer(Transform target)
    {
        agent.SetDestination(target.position);
        agent.speed = chaseSpeed;
    }

    Transform FindNearestFreeWandererInRange()
    {
        GameObject[] allWanderers = GameObject.FindGameObjectsWithTag("Wanderer");
        Transform nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject w in allWanderers)
        {
            Wanderer ws = w.GetComponent<Wanderer>();
            if (ws != null && !ws.isFollowing)
            {
                float dist = Vector3.Distance(transform.position, w.transform.position);
                if (dist < visionRange && dist < minDistance)
                {
                    minDistance = dist;
                    nearest = w.transform;
                }
            }
        }
        return nearest;
    }

    bool CanSeeWanderer(Transform target)
    {
        if (target == null) return false;
        Vector3 direction = target.position - transform.position;
        float distance = direction.magnitude;

        if (distance > visionRange) return false;
        if (Vector3.Angle(transform.forward, direction) > visionAngle * 0.5f) return false;

        if (Physics.Raycast(transform.position + Vector3.up * 1f, direction.normalized, distance, obstacleMask))
            return false;

        return true;
    }

    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 2f, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }
        result = Vector3.zero;
        return false;
    }

    public int AddFollowerAndGetIndex(Transform follower)
    {
        if (!followers.Contains(follower))
            followers.Add(follower);
        return followers.Count - 1;
    }

    public int GetFollowerCount()
    {
        followers.RemoveAll(f => f == null);
        return followers.Count;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }
}