using UnityEngine;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f; 
    public Transform orientation; 

    [Header("Tilt Control (Gyro)")]
    public float sensitivity = 3.5f;
    public float deadZone = 0.05f;

    [Header("Jump")]
    public float jumpForce = 7f;
    public float groundCheckDist = 0.7f; 

    [Header("Roll Animation")]
    public bool enableRolling = true;
    public float ballRadius = 0.5f;

    [Header("Game Rules")]
    public float fallThreshold = -10f;

    private Rigidbody rb;
    private Vector3 currentMoveDir;
    private bool isGrounded;
    private Quaternion rollAccum = Quaternion.identity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.freezeRotation = false;
            rb.useGravity = true;
            rb.sleepThreshold = 0f;
            Debug.Log("[WATCH] Rigidbody detected.");
        }

        // Cari kamera otomatis jika orientation kosong
        if (orientation == null && Camera.main != null)
        {
            orientation = Camera.main.transform;
            Debug.Log("[WATCH] Orientation set to Camera.main automatically.");
        }
        
        rollAccum = transform.rotation;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        // Input Keyboard untuk Lompat
        if (Input.GetKeyDown(KeyCode.Space))
            GameSettings.JumpPressed = true;

        currentMoveDir = GetInput();

        // Ground check
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDist);
        
        // Jump Logic
        if (GameSettings.JumpPressed)
        {
            if (isGrounded && rb != null)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            }
            GameSettings.JumpPressed = false;
        }

        if (transform.position.y < fallThreshold) GameOver();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (currentMoveDir.sqrMagnitude > 0.001f)
        {
            float activeSpeed = moveSpeed;

            // ANTI-CLIMB Logic - Dimulai dari permukaan luar bola agar tidak menabrak diri sendiri
            RaycastHit hit;
            Vector3 rayStart = transform.position + currentMoveDir.normalized * (ballRadius + 0.05f);
            if (Physics.Raycast(rayStart, currentMoveDir, out hit, 0.2f))
            {
                // Jika menabrak dinding (kemiringan > 45 derajat)
                if (Vector3.Angle(hit.normal, Vector3.up) > 45f)
                {
                    // Jika sedang melompat/melayang, jangan biarkan dorong ke dinding (cegah manjat)
                    if (!isGrounded) activeSpeed = 0f; 
                    else activeSpeed *= 0.5f;
                }
            }

            rb.linearVelocity = new Vector3(
                currentMoveDir.x * activeSpeed,
                rb.linearVelocity.y,
                currentMoveDir.z * activeSpeed
            );

            if (enableRolling)
            {
                Vector3 rotAxis = Vector3.Cross(currentMoveDir.normalized, Vector3.up);
                float angle = currentMoveDir.magnitude * activeSpeed * (1f / ballRadius) * Mathf.Rad2Deg * Time.fixedDeltaTime;
                rollAccum = Quaternion.AngleAxis(angle, rotAxis) * rollAccum;
                transform.rotation = rollAccum;
            }
        }
        else
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            rb.angularVelocity = Vector3.zero;
        }
    }

    Vector3 GetInput()
    {
        Vector3 inputDir = Vector3.zero;

        // 1. Mobile Input
        if (GameSettings.Mode == GameSettings.InputMode.Joystick)
        {
            Vector2 joy = GameSettings.JoystickInput;
            inputDir = new Vector3(joy.x, 0f, joy.y);
        }
        else
        {
            Vector3 accel = Input.acceleration;
            float x = accel.x;
            float z = -accel.z; 
            if (Mathf.Abs(x) < deadZone) x = 0f;
            if (Mathf.Abs(z) < deadZone) z = 0f;
            inputDir = Vector3.ClampMagnitude(new Vector3(x, 0f, z) * sensitivity, 1f);
        }

        // 2. Keyboard Input (WASD)
        float kx = 0f;
        float kz = 0f;
        bool kbActive = false;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) { kz = 1f; kbActive = true; }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) { kz = -1f; kbActive = true; }
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) { kx = -1f; kbActive = true; }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) { kx = 1f; kbActive = true; }

        if (kbActive)
        {
            inputDir = new Vector3(kx, 0f, kz);
            if (Time.frameCount % 30 == 0) Debug.Log($"[WATCH] Keyboard Input Detected: {inputDir}");
        }

        // 3. Orientasi Kamera
        if (orientation != null && inputDir.sqrMagnitude > 0.001f)
        {
            Vector3 forward = orientation.forward;
            Vector3 right = orientation.right;
            forward.y = 0; right.y = 0;
            forward.Normalize(); right.Normalize();
            return (forward * inputDir.z + right * inputDir.x).normalized * inputDir.magnitude;
        }

        return inputDir;
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        if (GameUIManager.Instance != null) GameUIManager.Instance.PauseGame();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DeathZone")) GameOver();
        HandleCollection(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleCollection(collision.gameObject);
    }

    void HandleCollection(GameObject obj)
    {
        // Cek apakah objek ini atau parent-nya punya tag Stone Enemy
        bool isEnemy = obj.CompareTag("Stone Enemy");
        if (!isEnemy && obj.transform.parent != null)
        {
            isEnemy = obj.transform.parent.CompareTag("Stone Enemy");
        }

        if (isEnemy)
        {
            GameSettings.CollectedEnemies++;
            Debug.Log($"[WATCH] Musuh dikumpulkan! {GameSettings.CollectedEnemies} / {GameSettings.TotalEnemies}");
            
            if (GameUIManager.Instance != null)
            {
                GameUIManager.Instance.UpdateCounter(GameSettings.CollectedEnemies, GameSettings.TotalEnemies);
                if (GameSettings.CollectedEnemies >= GameSettings.TotalEnemies && GameSettings.TotalEnemies > 0)
                {
                    GameUIManager.Instance.ShowWin();
                }
            }

            // Hancurkan objek (hancurkan parent-nya jika tag-nya ada di parent)
            if (obj.transform.parent != null && obj.transform.parent.CompareTag("Stone Enemy"))
            {
                Destroy(obj.transform.parent.gameObject);
            }
            else
            {
                Destroy(obj);
            }
        }
        else
        {
            // Log untuk debugging apa yang ditabrak
            if (obj.name != "Ground" && obj.name != "Floor")
                Debug.Log($"[WATCH] Menabrak: {obj.name} (Tag: {obj.tag})");
        }
    }
}
