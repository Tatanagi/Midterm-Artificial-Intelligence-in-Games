using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class TeamFollowerDisplay : MonoBehaviour
{
    [Header("Team Displays")]
    public TextMeshProUGUI playerCountText;
    public TextMeshProUGUI enemyRedCountText;
    public TextMeshProUGUI enemyBlueCountText;

    [Header("Labels")]
    public string playerLabel = "Player : ";
    public string enemyRedLabel = "Enemy Red : ";
    public string enemyBlueLabel = "Enemy Blue : ";

    [Header("Win Condition")]
    public string conclusionSceneName = "Conclusion";
    public float delayBeforeLoad = 2f;

    private PlayerController playerController;
    private List<EnemyAI> allEnemies = new List<EnemyAI>();

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            playerController = playerObj.GetComponent<PlayerController>();

        RefreshEnemyList();

        if (playerCountText == null || enemyRedCountText == null || enemyBlueCountText == null)
            CreateDefaultUI();
    }

    void Update()
    {
        UpdateDisplays();
        CheckWinCondition();
    }

    private void RefreshEnemyList()
    {
        allEnemies.Clear();
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            EnemyAI ai = e.GetComponent<EnemyAI>();
            if (ai != null) allEnemies.Add(ai);
        }
    }

    private void UpdateDisplays()
    {
        // Player Count
        if (playerCountText != null && playerController != null)
            playerCountText.text = $"{playerLabel}{playerController.GetFollowerCount()}";

        // Count Red & Blue
        int redCount = 0, blueCount = 0;

        foreach (EnemyAI enemy in allEnemies)
        {
            if (enemy == null) continue;
            int count = enemy.GetFollowerCount();

            if (enemy.enemyColor == Color.red || enemy.enemyColor.r > 0.7f)
                redCount += count;
            else if (enemy.enemyColor == Color.blue || enemy.enemyColor.b > 0.7f)
                blueCount += count;
        }

        // Red Counter
        if (enemyRedCountText != null)
        {
            if (redCount > 0)
            {
                enemyRedCountText.text = $"{enemyRedLabel}{redCount}";
                enemyRedCountText.gameObject.SetActive(true);
            }
            else
            {
                enemyRedCountText.gameObject.SetActive(false);
            }
        }

        // Blue Counter
        if (enemyBlueCountText != null)
        {
            if (blueCount > 0)
            {
                enemyBlueCountText.text = $"{enemyBlueLabel}{blueCount}";
                enemyBlueCountText.gameObject.SetActive(true);
            }
            else
            {
                enemyBlueCountText.gameObject.SetActive(false);
            }
        }
    }

    private void CheckWinCondition()
    {
        allEnemies.RemoveAll(e => e == null);

        if (allEnemies.Count == 0)
        {
            Invoke(nameof(LoadConclusionScene), delayBeforeLoad);
        }
    }

    private void LoadConclusionScene()
    {
        ConclusionManager.SetWin();
        SceneManager.LoadScene(conclusionSceneName);
    }

    public void RegisterEnemy(EnemyAI newEnemy)
    {
        allEnemies.RemoveAll(e => e == null);

        if (newEnemy != null && !allEnemies.Contains(newEnemy))
            allEnemies.Add(newEnemy);
    }

    private void CreateDefaultUI()
    {
        GameObject canvasObj = new GameObject("TeamUI_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        System.Func<string, Vector2, TextMeshProUGUI> createText = (name, pos) =>
        {
            GameObject txtObj = new GameObject(name);
            txtObj.transform.SetParent(canvasObj.transform, false);
            RectTransform rect = txtObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(400, 60);

            TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 36;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Left;
            return tmp;
        };

        playerCountText = createText("PlayerCount", new Vector2(20, -30));
        enemyRedCountText = createText("EnemyRedCount", new Vector2(20, -90));
        enemyBlueCountText = createText("EnemyBlueCount", new Vector2(20, -150));
    }
}