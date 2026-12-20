using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// CubeVerse touch controls (added for the Galaxy A32 build of Roblox-Unity).
// Runtime-created UI so no scene needs editing: it appears in every gameplay
// scene that contains a RobloxianController player, and stays hidden in menus.
// Desktop keyboard/mouse control is untouched: the controller only falls back
// to these values when the keyboard axes are (near) zero.
public static class CubeVerseTouchControls
{
    public static Vector2 TouchAxis = Vector2.zero; // x = strafe, y = forward
    public static bool JumpHeld = false;
}

public class CubeVerseTouchControlsBehaviour : MonoBehaviour
{
    static CubeVerseTouchControlsBehaviour instance;

    GameObject controlsRoot;
    RectTransform joystickBase;
    RectTransform joystickKnob;
    RectTransform jumpButton;
    Image joystickBaseImage;

    int joystickFinger = -1;
    int jumpFinger = -1;
    int camFingerA = -1;
    int camFingerB = -1;
    float camYaw;
    float camPitch;
    float camDist = 12f;
    bool camInit = false;
    bool camMoved = false;
    Camera lastCam;
    float lastPinch = 0f;
    RobloxianController player;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (instance != null) return;
        bool mobile = Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld;
        if (!mobile)
        {
            // Desktop/editor keeps the original WASD + mouse behaviour only.
            return;
        }
        var go = new GameObject("CubeVerseTouchControls");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<CubeVerseTouchControlsBehaviour>();
    }

    void BuildUI()
    {
        var canvasGo = new GameObject("CubeVerseTouch");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycastBlockerless>();

        controlsRoot = new GameObject("ControlsRoot");
        controlsRoot.transform.SetParent(canvasGo.transform, false);

        Sprite circle = MakeCircleSprite(128, 255, 255, 255, 90);
        Sprite knobSprite = MakeCircleSprite(128, 255, 255, 255, 220);
        Sprite jumpSprite = MakeCircleSprite(160, 140, 255, 170, 235);

        joystickBase = MakeImage("JoystickBase", controlsRoot.transform, circle,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(120f, 120f), new Vector2(230f, 230f));
        joystickBaseImage = joystickBase.GetComponent<Image>();
        joystickBaseImage.color = new Color(1f, 1f, 1f, 0.55f);

        joystickKnob = MakeImage("JoystickKnob", controlsRoot.transform, knobSprite,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(120f, 120f), new Vector2(100f, 100f));

        jumpButton = MakeImage("JumpButton", controlsRoot.transform, jumpSprite,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-120f, 120f), new Vector2(170f, 170f));
        // Simple up-arrow drawn as a texture (no legacy font dependency).
        var arrow = MakeImage("JumpArrow", controlsRoot.transform, MakeArrowSprite(128),
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-120f, 120f), new Vector2(90f, 90f));
        arrow.GetComponent<Image>().color = Color.white;

        SceneManager.sceneLoaded += (scene, mode) => { lastCam = null; camInit = false; player = null; };
    }

    void Awake()
    {
        BuildUI();
    }

    RectTransform MakeImage(string name, Transform parent, Sprite sprite, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    Sprite MakeCircleSprite(int size, byte r, byte g, byte b, byte a)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        float c = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                bool inside = d <= c - 2f;
                pixels[y * size + x] = inside ? new Color32(r, g, b, a) : new Color32(r, g, b, 0);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    Sprite MakeArrowSprite(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = x / (float)size;
                float ny = y / (float)size;
                bool head = ny > 0.45f && ny < 0.85f && Mathf.Abs(nx - 0.5f) < (0.85f - ny) * 0.9f;
                bool shaft = ny >= 0.15f && ny <= 0.5f && Mathf.Abs(nx - 0.5f) < 0.11f;
                pixels[y * size + x] = (head || shaft) ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    bool InsideRect(RectTransform rt, Vector2 screenPos)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(rt, screenPos, null);
    }

    void Update()
    {
        if (controlsRoot == null) return;

        if (player == null) player = FindObjectOfType<RobloxianController>();
        bool inGameplay = player != null;
        if (controlsRoot.activeSelf != inGameplay) controlsRoot.SetActive(inGameplay);
        if (!inGameplay)
        {
            CubeVerseTouchControls.TouchAxis = Vector2.zero;
            CubeVerseTouchControls.JumpHeld = false;
            joystickFinger = jumpFinger = camFingerA = camFingerB = -1;
            return;
        }

        CubeVerseTouchControls.TouchAxis = Vector2.zero;
        CubeVerseTouchControls.JumpHeld = false;
        float pinchNow = 0f;
        bool twoCamFingers = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            Vector2 pos = t.position;

            if (t.fingerId == joystickFinger)
            {
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    joystickFinger = -1;
                    joystickKnob.anchoredPosition = new Vector2(120f, 120f);
                }
                else
                {
                    Vector2 basePos;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(joystickBase, pos, null, out basePos);
                    Vector2 offset = Vector2.ClampMagnitude(basePos / 80f, 1f);
                    CubeVerseTouchControls.TouchAxis = offset;
                    joystickKnob.anchoredPosition = new Vector2(120f, 120f) + offset * 60f;
                }
                continue;
            }
            if (t.fingerId == jumpFinger)
            {
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) jumpFinger = -1;
                else CubeVerseTouchControls.JumpHeld = true;
                continue;
            }

            // Camera fingers: any touch that is not joystick/jump.
            if (t.phase == TouchPhase.Began)
            {
                if (InsideRect(jumpButton, pos)) { jumpFinger = t.fingerId; CubeVerseTouchControls.JumpHeld = true; continue; }
                if (InsideRect(joystickBase, pos)) { joystickFinger = t.fingerId; continue; }
                if (camFingerA == -1) camFingerA = t.fingerId;
                else if (camFingerB == -1) { camFingerB = t.fingerId; twoCamFingers = true; }
                continue;
            }
            if (t.fingerId == camFingerA || t.fingerId == camFingerB)
            {
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    if (t.fingerId == camFingerA) camFingerA = camFingerB;
                    camFingerB = -1;
                    lastPinch = 0f;
                }
                else
                {
                    ApplyCameraDrag(t.deltaPosition);
                }
            }
        }

        // Jump button may also be the first touch of a frame pair; keep held state from live touches.
        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            if (t.fingerId == jumpFinger && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
                CubeVerseTouchControls.JumpHeld = true;
        }

        // Pinch zoom when both camera fingers are down.
        if (camFingerA != -1 && camFingerB != -1)
        {
            Vector2 pa = Vector2.zero, pb = Vector2.zero;
            bool fa = false, fb = false;
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i);
                if (t.fingerId == camFingerA) { pa = t.position; fa = true; }
                if (t.fingerId == camFingerB) { pb = t.position; fb = true; }
            }
            if (fa && fb)
            {
                float d = Vector2.Distance(pa, pb);
                if (lastPinch > 0f && d > 0f)
                {
                    camMoved = true;
                    camDist = Mathf.Clamp(camDist * (lastPinch / d), 6f, 30f);
                }
                lastPinch = d;
                pinchNow = d;
            }
        }
        else lastPinch = 0f;

        UpdateCameraFollow();
    }

    void ApplyCameraDrag(Vector2 delta)
    {
        if (camFingerA != -1 && camFingerB != -1) return; // pinch owns the gesture
        camMoved = true;
        camYaw -= delta.x * 0.25f;
        camPitch = Mathf.Clamp(camPitch + delta.y * 0.2f, -10f, 70f);
    }

    void UpdateCameraFollow()
    {
        Camera cam = Camera.main;
        if (cam == null || player == null) return;

        if (cam != lastCam || !camInit)
        {
            lastCam = cam;
            Vector3 off = cam.transform.position - player.transform.position;
            camDist = Mathf.Clamp(off.magnitude, 6f, 30f);
            camYaw = Mathf.Atan2(off.x, off.z) * Mathf.Rad2Deg;
            float horiz = new Vector2(off.x, off.z).magnitude;
            camPitch = Mathf.Atan2(off.y, horiz) * Mathf.Rad2Deg;
            camInit = true;
            return;
        }

        // Only drive the camera while a camera/pinch touch is active or it was
        // moved by touch this session; static upstream cameras stay until then.
        if (!camMoved) return;

        float pitchRad = camPitch * Mathf.Deg2Rad;
        float yawRad = camYaw * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(
            camDist * Mathf.Cos(pitchRad) * Mathf.Sin(yawRad),
            camDist * Mathf.Sin(pitchRad),
            camDist * Mathf.Cos(pitchRad) * Mathf.Cos(yawRad));
        cam.transform.position = player.transform.position + offset;
        cam.transform.LookAt(player.transform.position + Vector3.up * 1.5f);
    }
}

// Placeholder component kept out of the way: UI images above do not need a
// GraphicRaycaster, so this type only documents that intent in code.
public class GraphicRaycastBlockerless : MonoBehaviour { }
