using UnityEngine;
using UnityEngine.SceneManagement;

public class ConclusionManager : MonoBehaviour
{
    [Header("Screens")]
    public GameObject winScreen;
    public GameObject loseScreen;

    [Header("Sounds")]
    public AudioClip victorySound;     // Win fanfare
    public AudioClip loseSound;        // Defeat / game over sound

    private AudioSource audioSource;

    private static bool isPlayerWin = false;

    void Start()
    {
        // Hide both screens initially
        if (winScreen != null) winScreen.SetActive(false);
        if (loseScreen != null) loseScreen.SetActive(false);

        // Setup Audio Source
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0.85f;

        // Show correct screen + play sound
        if (isPlayerWin)
        {
            if (winScreen != null)
            {
                winScreen.SetActive(true);
                PlayVictorySound();
            }
        }
        else
        {
            if (loseScreen != null)
            {
                loseScreen.SetActive(true);
                PlayLoseSound();
            }
        }
    }

    private void PlayVictorySound()
    {
        if (victorySound != null && audioSource != null)
            audioSource.PlayOneShot(victorySound);
    }

    private void PlayLoseSound()
    {
        if (loseSound != null && audioSource != null)
            audioSource.PlayOneShot(loseSound);
    }

    public static void SetWin()
    {
        isPlayerWin = true;
    }

    public static void SetLose()
    {
        isPlayerWin = false;
    }

    public void RetryGame()
    {
        SceneManager.LoadScene("Master");
    }
}