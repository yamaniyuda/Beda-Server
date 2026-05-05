using UnityEngine;

public static class GameSettings
{
    public enum InputMode { Gyro, Joystick }

    public static InputMode Mode          = InputMode.Gyro;
    public static Vector2   JoystickInput = Vector2.zero;
    public static Vector2   CameraInput   = Vector2.zero;
    public static bool      JumpPressed   = false;

    // Statistik Progress Game
    public static int       CollectedEnemies = 0;
    public static int       TotalEnemies     = 0;

    // Paksa orientasi layar sesuai mode yang dipilih
    public static void ApplyOrientation()
    {
        Debug.Log($"[GameSettings] Applying orientation for Mode: {Mode}");
        
        if (Mode == InputMode.Gyro)
        {
            // Mode Gyro -> Portrait
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = true;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
            
            Screen.orientation = ScreenOrientation.Portrait;
        }
        else
        {
            // Mode Joystick -> Landscape
            // Kita set autorotate dulu agar OS mengizinkan rotasi
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            
            // Paksa ke Landscape Left
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }
        
        Debug.Log($"[GameSettings] Screen Orientation set to: {Screen.orientation}");
    }

    public static void AutoDetectMode()
    {
        Mode = (Screen.height > Screen.width) ? InputMode.Gyro : InputMode.Joystick;
        Debug.Log($"[GameSettings] Auto-detected Mode: {Mode} (W:{Screen.width} H:{Screen.height})");
    }

    public static void Save()
    {
        PlayerPrefs.SetInt("InputMode", (int)Mode);
        PlayerPrefs.Save();
    }

    public static void Load()
    {
        if (PlayerPrefs.HasKey("InputMode"))
        {
            Mode = (InputMode)PlayerPrefs.GetInt("InputMode");
        }
        else
        {
            AutoDetectMode();
        }

        ApplyOrientation();
    }
}
