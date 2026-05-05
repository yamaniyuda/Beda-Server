using UnityEngine;

public class Follower : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 5f;
    public float stopDistance = 1.5f;
    public bool isFollowing = false;

    private Rigidbody rb;
    private Collider col;
    private Renderer rend;

    void Start()
    {
        rb   = GetComponent<Rigidbody>();
        col  = GetComponent<Collider>();
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        if (!isFollowing || target == null) return;

        float stopSqr = stopDistance * stopDistance;
        float distSqr = (transform.position - target.position).sqrMagnitude;

        if (distSqr > stopSqr)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position = Vector3.Lerp(
                transform.position,
                target.position - direction * stopDistance,
                Time.deltaTime * followSpeed);

            transform.forward = direction;
        }
    }

    public void StartFollowing(Transform newTarget)
    {
        target = newTarget;
        isFollowing = true;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (col != null)
            col.isTrigger = true;

        // MaterialPropertyBlock tidak buat material instance baru = tidak memory leak
        if (rend != null)
        {
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            rend.GetPropertyBlock(mpb);
            mpb.SetColor("_BaseColor", Color.yellow);
            rend.SetPropertyBlock(mpb);
        }
    }
}
