using UnityEngine;
using UnityEngine.UI;

public class DEBUG_FPS : MonoBehaviour
{
    public Text fpsText;

    private float _smoothedDelta = 0.033f;
    private float _fps;
    private static DEBUG_FPS _instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreateOnMobile()
    {
#if UNITY_ANDROID || UNITY_IOS
        if (_instance == null && FindObjectOfType<DEBUG_FPS>() == null)
        {
            GameObject go = new GameObject("DEBUG_FPS");
            go.AddComponent<DEBUG_FPS>();
            DontDestroyOnLoad(go);
        }
#endif
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    void Update()
    {
        _smoothedDelta = Mathf.Lerp(_smoothedDelta, Time.unscaledDeltaTime, 0.1f);
        _fps = _smoothedDelta > 0f ? 1f / _smoothedDelta : 0f;

        if (fpsText != null)
        {
            fpsText.text = "D_FPS: <" + Mathf.CeilToInt(_fps).ToString() + ">";
        }
    }

    void OnGUI()
    {
        if (fpsText != null) return;

        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Screen.height / 36, 16, 28),
            fontStyle = FontStyle.Bold
        };
        style.normal.textColor = _fps >= 25f ? Color.green : (_fps >= 15f ? Color.yellow : Color.red);
        GUI.Label(new Rect(14f, 10f, 180f, 40f), $"FPS: {Mathf.RoundToInt(_fps)}", style);
    }
}