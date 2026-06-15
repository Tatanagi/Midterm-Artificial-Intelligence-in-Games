using UnityEngine;
using TMPro;
using UnityEngine.UI;        // ← Needed for CanvasScaler

public class LeaderNameDisplay : MonoBehaviour
{
    [Header("Leader Name Display Settings")]
    public string leaderName = "Leader";
    public Vector3 offset = new Vector3(0, 2.8f, 0); // Height above head
    public Color textColor = Color.white;
    public float fontSize = 4f;
    public bool alwaysFaceCamera = true;

    private TextMeshPro textMesh;
    private Canvas canvas;
    private Transform camTransform;

    void Start()
    {
        camTransform = Camera.main.transform;

        // Create World Space Canvas
        GameObject canvasObj = new GameObject("LeaderNameCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;

        // Canvas Scaler
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 25f;   // Higher = sharper text

        // Create TextMeshPro
        GameObject textObj = new GameObject("LeaderText");
        textObj.transform.SetParent(canvasObj.transform, false);

        textMesh = textObj.AddComponent<TextMeshPro>();

        // Setup Text
        textMesh.text = leaderName;
        textMesh.fontSize = fontSize;
        textMesh.color = textColor;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.textWrappingMode = TextWrappingModes.NoWrap;   // Fixed obsolete warning
        textMesh.rectTransform.sizeDelta = new Vector2(6f, 2f);

        // Scale for world space
        canvasObj.transform.localScale = new Vector3(0.08f, 0.08f, 0.08f);

        // Initial position
        UpdatePositionAndRotation();
    }

    void LateUpdate()
    {
        UpdatePositionAndRotation();
    }

    private void UpdatePositionAndRotation()
    {
        if (textMesh == null || canvas == null) return;

        // Position above head
        Vector3 headPos = transform.position + offset;
        canvas.transform.position = headPos;

        // Billboard (always face camera)
        if (alwaysFaceCamera && camTransform != null)
        {
            canvas.transform.LookAt(camTransform.position);
            canvas.transform.Rotate(0, 180f, 0); // Correct mirrored text
        }
    }

    public void SetLeaderName(string newName)
    {
        if (textMesh != null)
            textMesh.text = newName;
        leaderName = newName;
    }

    public void SetColor(Color newColor)
    {
        if (textMesh != null)
            textMesh.color = newColor;
    }

    private void OnDestroy()
    {
        if (canvas != null)
            Destroy(canvas.gameObject);
    }
}