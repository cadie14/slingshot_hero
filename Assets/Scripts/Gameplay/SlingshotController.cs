using UnityEngine;
using UnityEngine.InputSystem;

public class SlingshotController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HeroBall m_heroBall;
    [SerializeField] private LineRenderer m_aimLine;
    [SerializeField] private Transform m_launchPoint;

    [Header("Settings")]
    [SerializeField] private float m_minForce = 5f;
    [SerializeField] private float m_maxForce = 20f;
    [SerializeField] private float m_horizontalRange = 3.5f;
    [SerializeField] private float m_forceMultiplier = 5f;

    private bool m_isDragging;
    private Vector2 m_dragStart;
    private Vector2 m_dragCurrent;
    private bool m_hasLaunched;

    private Camera m_camera;
    private Mouse m_mouse;
    private Touchscreen m_touchscreen;

    private void Start()
    {
        m_camera = Camera.main;
        m_mouse = Mouse.current;
        m_touchscreen = Touchscreen.current;

        // Auto-find hero ball if not assigned
        if (m_heroBall == null)
            m_heroBall = FindObjectOfType<HeroBall>();

        // Auto-find aim line if not assigned
        if (m_aimLine == null)
        {
            var lr = FindObjectOfType<LineRenderer>();
            if (lr != null) m_aimLine = lr;
        }

        if (m_aimLine != null)
        {
            m_aimLine.positionCount = 2;
            m_aimLine.enabled = false;
        }
    }

    private void Update()
    {
        if (m_hasLaunched || GameManager.Instance.IsGameOver) return;

        HandleInput();
    }

    private bool GetPointerDown(out Vector2 screenPos)
    {
        screenPos = Vector2.zero;

        if (m_touchscreen != null && m_touchscreen.primaryTouch.press.wasPressedThisFrame)
        {
            screenPos = m_touchscreen.primaryTouch.position.ReadValue();
            return true;
        }

        if (m_mouse != null && m_mouse.leftButton.wasPressedThisFrame)
        {
            screenPos = m_mouse.position.ReadValue();
            return true;
        }

        return false;
    }

    private bool GetPointerHeld(out Vector2 screenPos)
    {
        screenPos = Vector2.zero;

        if (m_touchscreen != null && m_touchscreen.primaryTouch.press.isPressed)
        {
            screenPos = m_touchscreen.primaryTouch.position.ReadValue();
            return true;
        }

        if (m_mouse != null && m_mouse.leftButton.isPressed)
        {
            screenPos = m_mouse.position.ReadValue();
            return true;
        }

        return false;
    }

    private bool GetPointerUp()
    {
        if (m_touchscreen != null && m_touchscreen.primaryTouch.press.wasReleasedThisFrame)
            return true;

        if (m_mouse != null && m_mouse.leftButton.wasReleasedThisFrame)
            return true;

        return false;
    }

    private void HandleInput()
    {
        Vector2 screenPos;

        if (!m_isDragging && GetPointerDown(out screenPos))
        {
            m_dragStart = m_camera.ScreenToWorldPoint(screenPos);
            m_isDragging = true;
            if (m_aimLine != null) m_aimLine.enabled = true;
        }
        else if (m_isDragging && GetPointerHeld(out screenPos))
        {
            m_dragCurrent = m_camera.ScreenToWorldPoint(screenPos);
            UpdateAimLine();
        }
        else if (m_isDragging && GetPointerUp())
        {
            m_isDragging = false;
            if (m_aimLine != null) m_aimLine.enabled = false;
            LaunchBall();
        }
    }

    private void UpdateAimLine()
    {
        if (m_aimLine == null) return;

        Vector2 direction = m_dragStart - m_dragCurrent;
        Vector2 launchPos = m_launchPoint != null ? (Vector2)m_launchPoint.position : (Vector2)transform.position;

        m_aimLine.SetPosition(0, launchPos);
        m_aimLine.SetPosition(1, launchPos + direction.normalized * 2f);
    }

    private void LaunchBall()
    {
        Vector2 direction = m_dragStart - m_dragCurrent;
        float force = Mathf.Clamp(direction.magnitude * m_forceMultiplier, m_minForce, m_maxForce);

        if (direction.magnitude < 0.2f) return; // Too short drag, ignore

        if (m_heroBall == null) return;

        Vector2 launchForce = direction.normalized * force;
        m_heroBall.Launch(launchForce);
        m_hasLaunched = true;
    }

    public void SetHorizontalPosition(float normalizedX)
    {
        // normalizedX: -1 to 1
        float x = Mathf.Clamp(normalizedX, -1f, 1f) * m_horizontalRange;
        Vector3 pos = transform.position;
        pos.x = x;
        transform.position = pos;

        if (m_heroBall != null)
        {
            Vector3 ballPos = m_heroBall.transform.position;
            ballPos.x = x;
            m_heroBall.transform.position = ballPos;
        }
    }
}
