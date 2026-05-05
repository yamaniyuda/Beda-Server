using UnityEngine;

public class FloatingIndicator : MonoBehaviour
{
    public float bobSpeed = 3f;
    public float bobAmount = 0.3f;
    public float rotateSpeed = 90f;

    private Vector3 startPos;

    void Start()
    {
        // Catat posisi awal relatif terhadap parent (musuh)
        startPos = transform.localPosition;
    }

    void Update()
    {
        // Efek melayang naik turun menggunakan sin wave
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);

        // Efek berputar agar lebih dinamis
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }
}
