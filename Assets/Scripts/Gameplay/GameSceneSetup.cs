using UnityEngine;

/// <summary>
/// Placed in the GameScene to set up walls, camera, and spawn the hero ball.
/// This is a simpler alternative to LevelGenerator for quick testing.
/// </summary>
public class GameSceneSetup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject m_heroBallPrefab;
    [SerializeField] private GameObject m_enemyPrefab;

    [Header("Room Settings")]
    [SerializeField] private float m_roomWidth = 5.4f;
    [SerializeField] private float m_roomHeight = 9.6f;
    [SerializeField] private float m_wallThickness = 0.5f;

    [Header("Ball Settings")]
    [SerializeField] private Vector2 m_ballStartPos = new Vector2(0, -7.5f);

    private SlingshotController m_slingshot;

    private void Awake()
    {
        // Ensure GameManager exists
        if (GameManager.Instance == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }
    }

    private void Start()
    {
        SetupCamera();
        CreateWalls();
        SpawnEnemies();
        SpawnHeroBall();
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            // For 1080x1920 (9:16 ratio), orthographic size = half height in world units
            cam.orthographicSize = m_roomHeight / 2f;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
        }
    }

    private void CreateWalls()
    {
        float halfW = m_roomWidth / 2f;
        float halfH = m_roomHeight / 2f;

        // Left wall
        CreateWall("LeftWall", new Vector2(-halfW - m_wallThickness / 2f, 0),
            new Vector2(m_wallThickness, m_roomHeight));

        // Right wall
        CreateWall("RightWall", new Vector2(halfW + m_wallThickness / 2f, 0),
            new Vector2(m_wallThickness, m_roomHeight));

        // Top wall
        CreateWall("TopWall", new Vector2(0, halfH + m_wallThickness / 2f),
            new Vector2(m_roomWidth + m_wallThickness * 2, m_wallThickness));

        // Bottom boundary (no visual wall, ball falls out)
        // Dead zone is handled by HeroBall.m_bottomBoundary
    }

    private void CreateWall(string wallName, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.position = position;
        wall.transform.localScale = new Vector3(size.x, size.y, 1f);

        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        // collider size is 1x1 because the transform.localScale handles the size

        // Visual
        SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite(4, Color.white);
        sr.color = new Color(0.3f, 0.4f, 0.6f);
    }

    private void SpawnEnemies()
    {
        int level = GameManager.Instance.CurrentLevel;
        int enemyCount = 3 + (level - 1) * 2; // 3, 5, 7, 9, ...

        float minX = -m_roomWidth * 0.35f;
        float maxX = m_roomWidth * 0.35f;
        float minY = -m_roomHeight * 0.1f;
        float maxY = m_roomHeight * 0.35f;

        GameManager.Instance.InitLevel(enemyCount);

        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 pos;
            int attempts = 0;
            do
            {
                float x = Random.Range(minX, maxX);
                float y = Random.Range(minY, maxY);
                pos = new Vector2(x, y);
                attempts++;
            } while (attempts < 50 && IsPositionOccupied(pos));

            if (m_enemyPrefab != null)
            {
                Instantiate(m_enemyPrefab, pos, Quaternion.identity);
            }
            else
            {
                CreateDefaultEnemy(pos, i);
            }
        }
    }

    private bool IsPositionOccupied(Vector2 pos)
    {
        Collider2D hit = Physics2D.OverlapCircle(pos, 0.6f);
        return hit != null;
    }

    private void CreateDefaultEnemy(Vector2 pos, int index)
    {
        GameObject enemy = new GameObject($"Enemy_{index}");
        enemy.transform.position = pos;
        enemy.tag = "Enemy";
        enemy.layer = LayerMask.NameToLayer("Default");

        SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(32, Color.white);
        sr.color = new Color(0.9f, 0.2f, 0.2f);
        enemy.transform.localScale = new Vector3(0.8f, 0.8f, 1f);

        CircleCollider2D col = enemy.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;

        enemy.AddComponent<Enemy>();
    }

    private void SpawnHeroBall()
    {
        GameObject ball;
        if (m_heroBallPrefab != null)
        {
            ball = Instantiate(m_heroBallPrefab, m_ballStartPos, Quaternion.identity);
        }
        else
        {
            ball = CreateDefaultHeroBall();
        }

        // Create slingshot controller
        GameObject slingshotObj = new GameObject("SlingshotController");
        slingshotObj.transform.position = m_ballStartPos;
        SlingshotController slingshot = slingshotObj.AddComponent<SlingshotController>();

        // Create aim line
        GameObject lineObj = new GameObject("AimLine");
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = Color.yellow;
        lr.endColor = Color.yellow;
        lr.positionCount = 2;
        lr.enabled = false;
    }

    private GameObject CreateDefaultHeroBall()
    {
        GameObject ball = new GameObject("HeroBall");
        ball.transform.position = m_ballStartPos;
        ball.transform.localScale = new Vector3(0.6f, 0.6f, 1f);

        SpriteRenderer sr = ball.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(32, Color.white);
        sr.color = new Color(0.2f, 0.8f, 1f);
        sr.sortingOrder = 5;

        CircleCollider2D col = ball.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;

        Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0.5f;
        rb.linearDamping = 0.2f;
        rb.angularDamping = 0.5f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Bouncy material
        PhysicsMaterial2D bounceMat = new PhysicsMaterial2D("BallBounce");
        bounceMat.bounciness = 0.7f;
        bounceMat.friction = 0.1f;
        rb.sharedMaterial = bounceMat;

        ball.AddComponent<HeroBall>();

        return ball;
    }

    /// <summary>
    /// Creates a simple circle sprite at runtime (no asset required).
    /// </summary>
    private Sprite CreateCircleSprite(int resolution, Color color)
    {
        Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        float center = resolution / 2f;
        float radius = center - 1f;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                if (dist <= radius)
                {
                    tex.SetPixel(x, y, color);
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        tex.filterMode = FilterMode.Bilinear;
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
    }

    /// <summary>
    /// Creates a simple square (filled) sprite at runtime.
    /// </summary>
    private Sprite CreateSquareSprite(int resolution, Color color)
    {
        Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[resolution * resolution];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Point;
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
    }
}
