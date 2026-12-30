using UnityEngine;

/// <summary>
/// Lightweight, zero-dependency touch controls overlay for Android.
/// Uses OnGUI so it works without manually wiring up Canvas prefabs in the Unity Editor.
/// Attach to any persistent GameObject in LoadingScene or SchoolScene.
/// </summary>
public class MobileTouchOverlay : MonoBehaviour
{
    public static MobileTouchOverlay Instance { get; private set; }

    [Header("Visibility")]
    [SerializeField] private bool forceShowInEditor = false;

    [Header("Sensitivity")]
    [SerializeField] private float joystickRadius = 80f;
    [SerializeField] private float lookSensitivity = 0.25f;

    // Shared input state for player / camera scripts to read
    public static Vector2 MoveInput { get; private set; }
    public static Vector2 LookDelta { get; private set; }
    public static bool RunHeld { get; private set; }
    public static bool InteractDown { get; private set; }
    public static bool AttackDown { get; private set; }
    public static bool CrouchDown { get; private set; }
    public static bool PauseDown { get; private set; }

    private int _joystickFingerId = -1;
    private Vector2 _joystickOrigin;
    private Vector2 _joystickCurrent;

    private int _lookFingerId = -1;
    private Vector2 _lastLookPos;

    private Rect _interactRect;
    private Rect _attackRect;
    private Rect _runRect;
    private Rect _crouchRect;
    private Rect _pauseRect;

    private bool _interactQueued;
    private bool _attackQueued;
    private bool _crouchQueued;
    private bool _pauseQueued;

    private bool ShouldShow =>
#if UNITY_ANDROID || UNITY_IOS
        true;
#else
        forceShowInEditor;
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreateOnMobile()
    {
#if UNITY_ANDROID || UNITY_IOS
        if (Instance == null)
        {
            GameObject go = new GameObject("MobileTouchOverlay");
            go.AddComponent<MobileTouchOverlay>();
        }
#endif
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (!ShouldShow)
        {
            MoveInput = Vector2.zero;
            LookDelta = Vector2.zero;
            return;
        }

        UpdateButtonRects();

        // Consume one-frame button presses
        InteractDown = _interactQueued;
        AttackDown = _attackQueued;
        CrouchDown = _crouchQueued;
        PauseDown = _pauseQueued;
        _interactQueued = false;
        _attackQueued = false;
        _crouchQueued = false;
        _pauseQueued = false;

        Vector2 frameLook = Vector2.zero;
        bool runTouch = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            // Convert bottom-left screen pos to top-left GUI coords for button hit-testing
            Vector2 guiPos = new Vector2(t.position.x, Screen.height - t.position.y);

            if (t.phase == TouchPhase.Began)
            {
                if (_interactRect.Contains(guiPos)) { _interactQueued = true; continue; }
                if (_attackRect.Contains(guiPos)) { _attackQueued = true; continue; }
                if (_crouchRect.Contains(guiPos)) { _crouchQueued = true; continue; }
                if (_pauseRect.Contains(guiPos)) { _pauseQueued = true; continue; }
                if (_runRect.Contains(guiPos)) { runTouch = true; continue; }

                if (t.position.x < Screen.width * 0.45f && _joystickFingerId == -1)
                {
                    _joystickFingerId = t.fingerId;
                    _joystickOrigin = t.position;
                    _joystickCurrent = t.position;
                }
                else if (t.position.x >= Screen.width * 0.45f && _lookFingerId == -1)
                {
                    _lookFingerId = t.fingerId;
                    _lastLookPos = t.position;
                }
            }
            else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
            {
                if (_runRect.Contains(guiPos))
                {
                    runTouch = true;
                }

                if (t.fingerId == _joystickFingerId)
                {
                    _joystickCurrent = t.position;
                }
                else if (t.fingerId == _lookFingerId)
                {
                    frameLook += (t.position - _lastLookPos) * lookSensitivity;
                    _lastLookPos = t.position;
                }
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                if (t.fingerId == _joystickFingerId)
                {
                    _joystickFingerId = -1;
                    _joystickOrigin = Vector2.zero;
                    _joystickCurrent = Vector2.zero;
                }
                else if (t.fingerId == _lookFingerId)
                {
                    _lookFingerId = -1;
                }
            }
        }

        if (_joystickFingerId != -1)
        {
            Vector2 delta = _joystickCurrent - _joystickOrigin;
            MoveInput = Vector2.ClampMagnitude(delta / joystickRadius, 1f);
        }
        else
        {
            MoveInput = Vector2.zero;
        }

        LookDelta = frameLook;
        RunHeld = runTouch;
    }

    private void UpdateButtonRects()
    {
        float btn = Mathf.Clamp(Screen.height * 0.12f, 64f, 110f);
        float pad = btn * 0.2f;
        float right = Screen.width - pad;
        float bottom = Screen.height - pad;

        _interactRect = new Rect(right - btn, bottom - btn, btn, btn);
        _attackRect = new Rect(right - (btn * 2f) - pad, bottom - btn, btn, btn);
        _runRect = new Rect(right - btn, bottom - (btn * 2f) - pad, btn, btn);
        _crouchRect = new Rect(right - (btn * 2f) - pad, bottom - (btn * 2f) - pad, btn, btn);
        _pauseRect = new Rect(right - (btn * 0.85f), pad, btn * 0.85f, btn * 0.65f);
    }

    void OnGUI()
    {
        if (!ShouldShow) return;

        GUI.backgroundColor = new Color(1f, 1f, 1f, 0.35f);

        GUI.Button(_interactRect, "E");
        GUI.Button(_attackRect, "F");
        GUI.Button(_runRect, RunHeld ? "RUN*" : "RUN");
        GUI.Button(_crouchRect, "C");
        GUI.Button(_pauseRect, "II");

        // Draw active virtual joystick indicator
        if (_joystickFingerId != -1)
        {
            Vector2 originGui = new Vector2(_joystickOrigin.x, Screen.height - _joystickOrigin.y);
            Vector2 clamped = Vector2.ClampMagnitude(_joystickCurrent - _joystickOrigin, joystickRadius);
            Vector2 knobGui = new Vector2(_joystickOrigin.x + clamped.x, Screen.height - (_joystickOrigin.y + clamped.y));

            float outer = joystickRadius * 2f;
            float inner = joystickRadius * 0.7f;
            GUI.Box(new Rect(originGui.x - joystickRadius, originGui.y - joystickRadius, outer, outer), "");
            GUI.Button(new Rect(knobGui.x - inner * 0.5f, knobGui.y - inner * 0.5f, inner, inner), "");
        }

        GUI.backgroundColor = Color.white;
    }
}
