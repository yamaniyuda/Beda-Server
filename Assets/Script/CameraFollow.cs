using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Posisi")]
    public float distance = 5.5f;
    public float height = 3.5f;

    [Header("Smoothing")]
    public float horizontalSmooth  = 0.25f;
    public float verticalSmooth    = 0.4f;
    // Degrees per second untuk rotasi manual (joystick / swipe). Default 150 = putaran penuh ~2.4 detik.
    public float rotationSpeed     = 150f;
    // Kecepatan auto-follow kamera di mode Gyro (0-1 per frame lerp factor dasar).
    public float autoFollowSpeed   = 4f;

    [Header("Optimasi Render")]
    public float farClipPlane = 150f;

    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float smoothedY;
    private Vector3 camDir;
    private Vector3 lastTargetPos;
    private Camera cam;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("[CameraFollow] Target belum di-assign! Assign Player ke field Target di Inspector.");
            return;
        }

        lastTargetPos = target.position;
        camDir = -target.forward;
        camDir.y = 0;
        if (camDir == Vector3.zero) camDir = Vector3.back;
        camDir.Normalize();

        smoothedY = target.position.y + height;

        cam = GetComponent<Camera>();
        if (cam != null)
            cam.farClipPlane = farClipPlane;

        Debug.Log($"[CameraFollow] Inisialisasi selesai. Target: {target.name}, " +
                  $"Mode: {GameSettings.Mode}, Distance: {distance}, Height: {height}");
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 moveDir = target.position - lastTargetPos;
        lastTargetPos = target.position;
        moveDir.y = 0;

        Vector2 camIn = GameSettings.CameraInput;

        if (camIn.sqrMagnitude > 0.001f)
        {
            // Rotasi manual: CameraInput [-1,1], rotationSpeed dalam degrees/second
            float yaw = camIn.x * rotationSpeed * Time.deltaTime;
            camDir = Quaternion.Euler(0, yaw, 0) * camDir;
        }
        else if (GameSettings.Mode == GameSettings.InputMode.Gyro && moveDir.sqrMagnitude > 0.000025f)
        {
            // Auto-follow di Gyro — slerp smooth ke arah belakang pemain
            Vector3 targetDir = -moveDir.normalized;
            float   t         = Mathf.Clamp01(Time.deltaTime * autoFollowSpeed);
            camDir = Vector3.Slerp(camDir, targetDir, t);
        }

        Vector3 targetHPos = new Vector3(
            target.position.x + camDir.x * distance,
            0f,
            target.position.z + camDir.z * distance);

        Vector3 currentHPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 smoothedH = Vector3.SmoothDamp(currentHPos, targetHPos, ref horizontalVelocity, horizontalSmooth);

        float targetY = target.position.y + height;
        smoothedY = Mathf.SmoothDamp(smoothedY, targetY, ref verticalVelocity, verticalSmooth);

        transform.position = new Vector3(smoothedH.x, smoothedY, smoothedH.z);
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
