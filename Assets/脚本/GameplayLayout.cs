using UnityEngine;

[DefaultExecutionOrder(-500)]
public class GameplayLayout : MonoBehaviour
{
    public Camera gameCamera;
    public RectTransform playArea;
    public SpawnController spawner;
    public BoxCollider2D leftWall;
    public BoxCollider2D rightWall;
    public BoxCollider2D floor;
    public BoxCollider2D ceiling;

    private readonly Vector3[] corners = new Vector3[4];
    private Vector2Int lastScreenSize;
    private Rect lastSafeArea;
    private Vector3 lastBottomLeft;
    private Vector3 lastTopRight;

    private void Start()
    {
        RefreshLayout();
    }

    private void LateUpdate()
    {
        if (playArea == null) return;
        playArea.GetWorldCorners(corners);
        if (lastScreenSize != new Vector2Int(Screen.width, Screen.height) || lastSafeArea != Screen.safeArea ||
            corners[0] != lastBottomLeft || corners[2] != lastTopRight) RefreshLayout();
    }

    public void RefreshLayout()
    {
        if (gameCamera == null || playArea == null || spawner == null) return;
        gameCamera.orthographicSize = 2.85f / gameCamera.aspect;
        SafeAreaLayout safeArea = playArea.GetComponentInParent<SafeAreaLayout>();
        if (Application.isPlaying && safeArea != null) safeArea.Apply();
        Canvas.ForceUpdateCanvases();
        playArea.GetWorldCorners(corners);
        Canvas canvas = playArea.GetComponentInParent<Canvas>();
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 bottomLeft = ToWorld(corners[0], uiCamera);
        Vector2 topRight = ToWorld(corners[2], uiCamera);
        float width = topRight.x - bottomLeft.x;
        float height = topRight.y - bottomLeft.y;
        const float thickness = 0.18f;
        PlaceWall(leftWall, new Vector2(bottomLeft.x, (bottomLeft.y + topRight.y) * 0.5f), new Vector2(thickness, height));
        PlaceWall(rightWall, new Vector2(topRight.x, (bottomLeft.y + topRight.y) * 0.5f), new Vector2(thickness, height));
        PlaceWall(floor, new Vector2((bottomLeft.x + topRight.x) * 0.5f, bottomLeft.y), new Vector2(width, thickness));
        PlaceWall(ceiling, new Vector2((bottomLeft.x + topRight.x) * 0.5f, topRight.y), new Vector2(width, thickness));
        spawner.transform.position = new Vector3((bottomLeft.x + topRight.x) * 0.5f, topRight.y - 0.85f, 0f);
        spawner.offset = Vector2.zero;
        spawner.spawnJitter = new Vector2(Mathf.Max(0f, width * 0.5f - 0.7f), 0.08f);
        Physics2D.SyncTransforms();
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        lastSafeArea = Screen.safeArea;
        lastBottomLeft = corners[0];
        lastTopRight = corners[2];
    }

    private Vector2 ToWorld(Vector3 position, Camera uiCamera)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, position);
        return gameCamera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, -gameCamera.transform.position.z));
    }

    private static void PlaceWall(BoxCollider2D wall, Vector2 position, Vector2 size)
    {
        if (wall == null) return;
        wall.transform.position = position;
        wall.transform.localScale = Vector3.one;
        wall.size = size;
    }
}
