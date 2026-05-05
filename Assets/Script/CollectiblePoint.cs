using UnityEngine;

public class CollectiblePoint : MonoBehaviour
{
    private LevelManager manager;
    private float pulseTime;
    private MaterialPropertyBlock mpb;
    private Renderer rend;

    void Start()
    {
        manager = Object.FindFirstObjectByType<LevelManager>();
        rend = GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
        mpb.SetColor("_Color", new Color(1f, 0.85f, 0f));
        rend.SetPropertyBlock(mpb);
    }

    void Update()
    {
        pulseTime += Time.deltaTime * 2.5f;
        float s = 1.2f + Mathf.Sin(pulseTime) * 0.2f;
        transform.localScale = Vector3.one * s;
        transform.Rotate(Vector3.up, 60f * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            manager?.OnCollect();
            Destroy(gameObject);
        }
    }
}
