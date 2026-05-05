using UnityEngine;

public class CinematicTour : MonoBehaviour
{
    [Header("Target & Speed")]
    public Transform centerPoint; 
    public Vector3 lookOffset = new Vector3(0, -2f, 0); // UBAH Y ke minus agar kamera lebih menunduk
    public float rotationSpeed = 8f; 
    public float orbitDistance = 25f;
    public float orbitHeight = 12f;

    [Header("Smoothing")]
    public bool useSmoothing = true;
    public float smoothSpeed = 2f;

    private Vector3 currentPos;
    private Quaternion currentRot;

    void Start()
    {
        if (centerPoint == null)
        {
            // Jika tidak ada target, cari titik (0,0,0) sebagai default
            GameObject temp = new GameObject("CinematicTarget");
            temp.transform.position = Vector3.zero;
            centerPoint = temp.transform;
        }
        
        currentPos = transform.position;
        currentRot = transform.rotation;
    }

    void LateUpdate()
    {
        if (centerPoint == null) return;

        // Hitung posisi orbit melingkar berdasarkan waktu
        float angle = Time.time * rotationSpeed;
        Vector3 offset = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0, Mathf.Cos(angle * Mathf.Deg2Rad)) * orbitDistance;
        
        Vector3 targetPos = centerPoint.position + offset + (Vector3.up * orbitHeight);
        
        if (useSmoothing)
        {
            // Pergerakan halus agar tidak kaku
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * smoothSpeed);
            
            // Rotasi halus menghadap ke tengah dunia + offset
            Vector3 targetLookPos = centerPoint.position + lookOffset;
            Quaternion targetRot = Quaternion.LookRotation(targetLookPos - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * smoothSpeed);
        }
        else
        {
            transform.position = targetPos;
            transform.LookAt(centerPoint.position + lookOffset);
        }
    }
}
