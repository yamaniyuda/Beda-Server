using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Hanya untuk Scene 0 (MainMenu). Panel di-assign dari Inspector.
public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject panelMainMenu;
    [SerializeField] private GameObject panelLevelSelect;
    [SerializeField] private GameObject panelSettings;

    [Header("Settings Buttons")]
    [SerializeField] private Button btnGyro;
    [SerializeField] private Button btnJoystick;

    private readonly Color colActive   = new Color(0.15f, 0.75f, 0.3f);
    private readonly Color colInactive = new Color(0.3f,  0.3f,  0.3f);

    void Awake()
    {
        Debug.Log("[MenuManager] Awake. Loading settings...");
        GameSettings.Load();
        ShowMainMenu();
    }

    // ── NAVIGASI ────────────────────────────────────────────
    public void ShowMainMenu()
    {
        Show(panelMainMenu);
        Hide(panelLevelSelect, panelSettings);
    }

    public void ShowLevelSelect()
    {
        Hide(panelMainMenu);
        Show(panelLevelSelect);
    }

    public void ShowSettingsFromMenu()
    {
        Hide(panelMainMenu, panelLevelSelect);
        Show(panelSettings);
        RefreshModeButtons();
    }

    public void GoBackFromSettings()
    {
        Hide(panelSettings);
        ShowMainMenu();
    }

    // ── LOAD LEVEL ──────────────────────────────────────────
    public void LoadLevel1() => SceneManager.LoadScene(1);
    public void LoadLevel2() => SceneManager.LoadScene(2);
    public void LoadLevel3() => SceneManager.LoadScene(3);

    // ── SETTINGS ────────────────────────────────────────────
    public void OnSelectGyro()
    {
        Debug.Log("[MenuManager] OnSelectGyro clicked");
        GameSettings.Mode = GameSettings.InputMode.Gyro;
        GameSettings.Save();
        GameSettings.ApplyOrientation();
        RefreshModeButtons();
    }

    public void OnSelectJoystick()
    {
        Debug.Log("[MenuManager] OnSelectJoystick clicked");
        GameSettings.Mode = GameSettings.InputMode.Joystick;
        GameSettings.Save();
        GameSettings.ApplyOrientation();
        RefreshModeButtons();
    }

    void RefreshModeButtons()
    {
        Debug.Log($"[MenuManager] Refreshing buttons. Current Mode: {GameSettings.Mode}");
        if (btnGyro != null)     SetButtonColor(btnGyro,     GameSettings.Mode == GameSettings.InputMode.Gyro);
        if (btnJoystick != null) SetButtonColor(btnJoystick, GameSettings.Mode == GameSettings.InputMode.Joystick);
    }

    void SetButtonColor(Button btn, bool active)
    {
        if (btn == null) return;
        Image img = btn.GetComponent<Image>();
        if (img != null) img.color = active ? colActive : colInactive;
    }

    // ── HELPERS ─────────────────────────────────────────────
    static void Show(GameObject go) { if (go) go.SetActive(true); }
    static void Hide(params GameObject[] gos) { foreach (var g in gos) if (g) g.SetActive(false); }
}
