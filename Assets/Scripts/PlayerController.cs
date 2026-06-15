using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;

    [Header("Waka Waka Sound")]
    public AudioClip wakaClip;
    private AudioSource wakaAudioSource;

    [Header("Collision Sound Effects")]
    public AudioClip wandererPickupSound;
    public AudioClip enemyCollisionSound;

    private AudioSource collisionAudioSource;

    private List<Transform> followers = new List<Transform>();
    private LeaderNameDisplay nameDisplay;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // === FIXED PHYSICS SETUP ===
        rb.mass = 1f;
        rb.linearDamping = 4f;
        rb.angularDamping = 5f;
        rb.useGravity = false;
        rb.freezeRotation = true;

        // Freeze Y position (prevents floating)
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezeRotationZ;

        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        nameDisplay = GetComponent<LeaderNameDisplay>();
        if (nameDisplay == null)
            nameDisplay = gameObject.AddComponent<LeaderNameDisplay>();

        nameDisplay.SetLeaderName("Player Hero");

        // Waka Waka Setup
        wakaAudioSource = gameObject.AddComponent<AudioSource>();
        wakaAudioSource.clip = wakaClip;
        wakaAudioSource.loop = true;
        wakaAudioSource.volume = 0.7f;
        wakaAudioSource.playOnAwake = false;

        // Collision SFX Setup
        collisionAudioSource = gameObject.AddComponent<AudioSource>();
        collisionAudioSource.loop = false;
        collisionAudioSource.playOnAwake = false;
        collisionAudioSource.volume = 0.8f;
    }

    void FixedUpdate()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(horizontal, 0f, vertical).normalized;

        if (movement.magnitude > 0.1f)
        {
            float currentSpeed = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                                ? runSpeed
                                : walkSpeed;

            Vector3 targetVelocity = movement * currentSpeed;

            rb.linearVelocity = new Vector3(
                Mathf.Lerp(rb.linearVelocity.x, targetVelocity.x, Time.fixedDeltaTime * 15f),
                0f,
                Mathf.Lerp(rb.linearVelocity.z, targetVelocity.z, Time.fixedDeltaTime * 15f)
            );

            if (!wakaAudioSource.isPlaying)
                wakaAudioSource.Play();
        }
        else
        {
            rb.linearVelocity = new Vector3(
                Mathf.Lerp(rb.linearVelocity.x, 0f, Time.fixedDeltaTime * 12f),
                0f,
                Mathf.Lerp(rb.linearVelocity.z, 0f, Time.fixedDeltaTime * 12f)
            );

            if (wakaAudioSource.isPlaying)
                wakaAudioSource.Stop();
        }
    }

    // ====================== COLLISION ======================
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (enemyCollisionSound != null && collisionAudioSource != null)
                collisionAudioSource.PlayOneShot(enemyCollisionSound);

            EnemyAI enemy = collision.gameObject.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                ResolveLeaderBattle(enemy);
            }
        }
    }

    private void ResolveLeaderBattle(EnemyAI enemy)
    {
        int myFollowers = GetFollowerCount();
        int enemyFollowers = enemy.GetFollowerCount();

        if (myFollowers < enemyFollowers)
        {
            Debug.Log("Player was defeated!");
            ConclusionManager.SetLose();
            SceneManager.LoadScene("Conclusion");
        }
        else if (enemyFollowers < myFollowers)
        {
            Debug.Log("Enemy was defeated!");
            enemy.DestroyAllFollowers();
            enemy.DestroyEnemy();
        }
    }

    // ====================== FOLLOWERS ======================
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

    public void DestroyAllFollowers()
    {
        foreach (Transform follower in followers)
        {
            if (follower != null)
                Destroy(follower.gameObject);
        }
        followers.Clear();
    }
}