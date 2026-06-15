using UnityEngine;
using UnityEngine.AI;

public class GameStartManager : MonoBehaviour
{
    [Header("Intro Music")]
    public AudioClip pacmanOST;
    public AudioSource audioSource;

    [Header("Delay Settings")]
    public float extraDelayAfterMusic = 0.5f;

    [Header("Objects to Control")]
    public GameObject player;
    public GameObject[] enemies;
    public GameObject[] wanderers;

    private bool gameStarted = false;

    void Awake()
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.clip = pacmanOST;
        audioSource.loop = false;
        audioSource.playOnAwake = false;

        // Freeze the game from the start
        SetMovementEnabled(false);
        SetNavMeshAgentsStopped(true);
    }

    void Start()
    {
        if (pacmanOST != null)
        {
            audioSource.Play();
            Invoke(nameof(StartGameAfterMusic), pacmanOST.length + extraDelayAfterMusic);
        }
        else
        {
            StartGameImmediately();
        }
    }

    private void StartGameAfterMusic()
    {
        StartGameImmediately();
    }

    private void StartGameImmediately()
    {
        if (gameStarted) return;

        gameStarted = true;
        SetMovementEnabled(true);
        SetNavMeshAgentsStopped(false);

        Debug.Log("🎵 Intro music finished - Game Started!");
    }

    private void SetMovementEnabled(bool enabled)
    {
        // Player
        if (player != null)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.enabled = enabled;
        }

        // Enemies
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
                if (enemyAI != null) enemyAI.enabled = enabled;
            }
        }

        // Wanderers
        foreach (GameObject wanderer in wanderers)
        {
            if (wanderer != null)
            {
                Wanderer w = wanderer.GetComponent<Wanderer>();
                if (w != null) w.enabled = enabled;
            }
        }
    }

    private void SetNavMeshAgentsStopped(bool stopped)
    {
        // Extra safety for NavMeshAgents
        if (player != null)
        {
            NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
            if (agent != null) agent.isStopped = stopped;
        }

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
                if (agent != null) agent.isStopped = stopped;
            }
        }

        foreach (GameObject wanderer in wanderers)
        {
            if (wanderer != null)
            {
                NavMeshAgent agent = wanderer.GetComponent<NavMeshAgent>();
                if (agent != null) agent.isStopped = stopped;
            }
        }
    }
}