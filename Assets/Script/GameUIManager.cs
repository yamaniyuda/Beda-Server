using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject panelHUD;
    [SerializeField] private GameObject panelPause;
    [SerializeField] private GameObject panelSettings;
    [SerializeField] private GameObject panelJoystick;
    [SerializeField] private GameObject panelWin;

    [Header("HUD")]
    [SerializeField] private Text counterText;

    [Header("Settings Buttons")]
    [SerializeField] private Button btnGyro;
    [SerializeField] private Button btnJoystick;

    [Header("Joystick")]
    [SerializeField] private RectTransform joyLBg;
    [SerializeField] private RectTransform joyLHandle;
    [SerializeField] private RectTransform joyRBg;
    [SerializeField] private RectTransform joyRHandle;

    private readonly Color colActive   = new Color(0.15f, 0.75f, 0.3f);
    private readonly Color colInactive = new Color(0.3f,  0.3f,  0.3f);
    private const float JoyRadius = 130f;

    private int     joyLFinger = -1, joyRFinger = -1;
    private Vector2 joyLOrigin, joyROrigin;
    private bool    isPlaying;
    private Canvas  mainCanvas;

    // Gyro: tracking kamera & jump per-finger
    private int     camFinger    = -1;
    private bool    camMoved     = false;
    private Vector2 tapStartPos;
    private float   tapStartTime;

    private int lastWidth, lastHeight;

    void Awake()
    {
        Instance      = this;
        mainCanvas    = FindFirstObjectByType<Canvas>();
        lastWidth     = Screen.width;
        lastHeight    = Screen.height;
        
        GameSettings.Load(); 
    }

    void Start() => StartLevel();

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            ResetAllJoysticks();
        }

        if (isPlaying)
        {
            bool shouldShowJoystick = (GameSettings.Mode == GameSettings.InputMode.Joystick);
            if (panelJoystick != null && panelJoystick.activeSelf != shouldShowJoystick)
                panelJoystick.SetActive(shouldShowJoystick);
        }

        if (panelJoystick != null && panelJoystick.activeSelf)
            HandleJoystick();

        if (isPlaying && GameSettings.Mode == GameSettings.InputMode.Gyro)
            HandleGyroInput();
    }

    // ── API UNTUK LEVELMANAGER ──────────────────────────────
    public void UpdateCounter(int collected, int required)
    {
        if (counterText != null)
            counterText.text = $"Kumpulkan: {collected} / {required}";
    }

    public void ShowWin()
    {
        isPlaying = false;
        Time.timeScale = 0f;
        Show(panelWin);
        Hide(panelHUD, panelJoystick, panelPause, panelSettings);
    }

    // ── GAME STATE ──────────────────────────────────────────
    void StartLevel()
    {
        Time.timeScale = 1f;
        isPlaying = true;
        Show(panelHUD);
        Hide(panelPause, panelSettings, panelWin);
        SetActive(panelJoystick, GameSettings.Mode == GameSettings.InputMode.Joystick);
        GameSettings.ApplyOrientation();

        // Inisialisasi Counter UI dengan data dari GameSettings
        UpdateCounter(GameSettings.CollectedEnemies, GameSettings.TotalEnemies);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        isPlaying = false;
        ResetAllJoysticks();
        Show(panelPause);
        Hide(panelHUD, panelJoystick);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isPlaying = true;
        Hide(panelPause, panelSettings);
        Show(panelHUD);
        SetActive(panelJoystick, GameSettings.Mode == GameSettings.InputMode.Joystick);
        GameSettings.ApplyOrientation();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void ShowSettingsFromPause()
    {
        Hide(panelPause);
        Show(panelSettings);
        RefreshModeButtons();
    }

    public void GoBackFromSettings()
    {
        Hide(panelSettings);
        Show(panelPause);
        SetActive(panelJoystick, GameSettings.Mode == GameSettings.InputMode.Joystick);
    }

    public void OnJumpPressed() => GameSettings.JumpPressed = true;

    public void OnSelectGyro()
    {
        GameSettings.Mode = GameSettings.InputMode.Gyro;
        GameSettings.Save();
        GameSettings.ApplyOrientation(); 
        RefreshModeButtons();
        SetActive(panelJoystick, false);
    }

    public void OnSelectJoystick()
    {
        GameSettings.Mode = GameSettings.InputMode.Joystick;
        GameSettings.Save();
        GameSettings.ApplyOrientation(); 
        RefreshModeButtons();
        SetActive(panelJoystick, true);
    }

    void RefreshModeButtons()
    {
        if (btnGyro != null)     SetButtonColor(btnGyro,     GameSettings.Mode == GameSettings.InputMode.Gyro);
        if (btnJoystick != null) SetButtonColor(btnJoystick, GameSettings.Mode == GameSettings.InputMode.Joystick);
    }

    void SetButtonColor(Button btn, bool active)
    {
        if (btn == null) return;
        Image img = btn.GetComponent<Image>();
        if (img != null) img.color = active ? colActive : colInactive;
    }

    // ── JOYSTICK HANDLING ────────────────────────────────────
    void HandleJoystick()
    {
        if (Input.touchCount > 0)
            HandleTouchDual();
        else
            HandleMouseDual();
    }

    void HandleTouchDual()
    {
        float halfW = Screen.width * 0.5f;
        bool lFound = false, rFound = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            bool isLeft = t.position.x < halfW;

            if (t.phase == TouchPhase.Began)
            {
                if (IsTouchOnButton(t.position)) continue;

                if (isLeft && joyLFinger == -1)
                {
                    joyLFinger = t.fingerId;
                    joyLOrigin = ScreenToCanvas(t.position);
                    if (joyLBg) { joyLBg.gameObject.SetActive(true); joyLBg.anchoredPosition = joyLOrigin; }
                }
                else if (!isLeft && joyRFinger == -1)
                {
                    joyRFinger = t.fingerId;
                    joyROrigin = ScreenToCanvas(t.position);
                    if (joyRBg) { joyRBg.gameObject.SetActive(true); joyRBg.anchoredPosition = joyROrigin; }
                }
            }
            
            if (t.fingerId == joyLFinger)
            {
                lFound = true;
                if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                    MoveJoyL(ScreenToCanvas(t.position));
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    ResetJoyL();
            }
            else if (t.fingerId == joyRFinger)
            {
                rFound = true;
                if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                    MoveJoyR(ScreenToCanvas(t.position));
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    ResetJoyR();
            }
        }
        
        if (!lFound && joyLFinger != -1) ResetJoyL();
        if (!rFound && joyRFinger != -1) ResetJoyR();
    }

    void HandleMouseDual()
    {
        bool isLeft = Input.mousePosition.x < Screen.width * 0.5f;
        if (Input.GetMouseButtonDown(0))
        {
            if (IsTouchOnButton(Input.mousePosition)) return;

            if (isLeft)
            {
                joyLFinger = 0;
                joyLOrigin = ScreenToCanvas(Input.mousePosition);
                if (joyLBg) { joyLBg.gameObject.SetActive(true); joyLBg.anchoredPosition = joyLOrigin; }
            }
            else
            {
                joyRFinger = 0;
                joyROrigin = ScreenToCanvas(Input.mousePosition);
                if (joyRBg) { joyRBg.gameObject.SetActive(true); joyRBg.anchoredPosition = joyROrigin; }
            }
        }
        if (Input.GetMouseButton(0))
        {
            if (joyLFinger == 0) MoveJoyL(ScreenToCanvas(Input.mousePosition));
            if (joyRFinger == 0) MoveJoyR(ScreenToCanvas(Input.mousePosition));
        }
        if (Input.GetMouseButtonUp(0)) ResetAllJoysticks();
    }

    bool IsTouchOnButton(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;
        var pe = new PointerEventData(EventSystem.current) { position = screenPos };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pe, results);
        foreach (var r in results)
            if (r.gameObject.GetComponent<Button>() != null) return true;
        return false;
    }

    void MoveJoyL(Vector2 pos) { if (!joyLHandle) return; var d = Vector2.ClampMagnitude(pos - joyLOrigin, JoyRadius); joyLHandle.anchoredPosition = d; GameSettings.JoystickInput = d / JoyRadius; }
    void MoveJoyR(Vector2 pos) { if (!joyRHandle) return; var d = Vector2.ClampMagnitude(pos - joyROrigin, JoyRadius); joyRHandle.anchoredPosition = d; GameSettings.CameraInput = d / JoyRadius; }

    void ResetJoyL() { joyLFinger = -1; if (joyLBg) joyLBg.gameObject.SetActive(false); if (joyLHandle) joyLHandle.anchoredPosition = Vector2.zero; GameSettings.JoystickInput = Vector2.zero; }
    void ResetJoyR() { joyRFinger = -1; if (joyRBg) joyRBg.gameObject.SetActive(false); if (joyRHandle) joyRHandle.anchoredPosition = Vector2.zero; GameSettings.CameraInput = Vector2.zero; }
    void ResetAllJoysticks() { ResetJoyL(); ResetJoyR(); }

    Vector2 ScreenToCanvas(Vector3 screenPos)
    {
        if (mainCanvas == null) return screenPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mainCanvas.GetComponent<RectTransform>(), screenPos, mainCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : mainCanvas.worldCamera, out Vector2 local);
        return local;
    }

    // Gyro mode: satu finger khusus untuk kamera, finger lain bisa tap untuk jump.
    // Tangan kanan swipe = putar kamera | Tap cepat = jump | Tangan kiri tilt HP = gerak.
    void HandleGyroInput()
    {
        if (Input.touchCount == 0)
        {
            camFinger = -1;
            GameSettings.CameraInput = Vector2.zero;
            return;
        }

        Vector2 newCamInput = Vector2.zero;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            if (t.phase == TouchPhase.Began)
            {
                // Finger pertama yang menyentuh = camera finger
                if (camFinger == -1)
                {
                    camFinger   = t.fingerId;
                    camMoved    = false;
                    tapStartPos  = t.position;
                    tapStartTime = Time.unscaledTime;
                }
            }

            if (t.fingerId != camFinger) continue;

            if (t.phase == TouchPhase.Moved)
            {
                camMoved = true;
                // Normalized ke [-1,1] dengan sensitivitas terkontrol
                newCamInput = new Vector2(
                    Mathf.Clamp(t.deltaPosition.x / Screen.width  * 6f, -1f, 1f),
                    Mathf.Clamp(t.deltaPosition.y / Screen.height * 6f, -1f, 1f));
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                // Tap cepat & tidak banyak gerak = jump
                bool isTap = !camMoved
                    && Vector2.Distance(t.position, tapStartPos) < 30f
                    && Time.unscaledTime - tapStartTime < 0.25f;
                if (isTap) GameSettings.JumpPressed = true;
                camFinger = -1;
            }
        }

        GameSettings.CameraInput = newCamInput;
    }

    static void Show(GameObject go) { if (go) go.SetActive(true); }
    static void Hide(params GameObject[] gos) { foreach (var g in gos) if (g) g.SetActive(false); }
    static void SetActive(GameObject go, bool v) { if (go) go.SetActive(v); }
}
