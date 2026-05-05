using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Spawn")]
    public int    totalSpawn   = 10;
    public string terrainName  = "Terrain_200x200";
    [Range(0f, 0.49f)]
    public float  edgeMargin   = 0.1f;

    private int required;
    private int collected;
    private AudioSource audioSource;
    private AudioClip   collectClip;

    void Start()
    {
        required    = totalSpawn / 2;
        collectClip = Resources.Load<AudioClip>("collect_sound");
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        SpawnCollectibles();
        GameUIManager.Instance?.UpdateCounter(collected, required);
    }

    // ── SPAWN ────────────────────────────────────────────────
    void SpawnCollectibles()
    {
        Terrain ter = FindTerrain();
        if (ter == null)
        {
            Debug.LogWarning($"[LevelManager] Terrain '{terrainName}' tidak ditemukan! Spawn dibatalkan.");
            return;
        }

        Vector3 origin = ter.transform.position;
        Vector3 size   = ter.terrainData.size;

        float marginX = size.x * edgeMargin;
        float marginZ = size.z * edgeMargin;

        float xMin = origin.x + marginX;
        float xMax = origin.x + size.x - marginX;
        float zMin = origin.z + marginZ;
        float zMax = origin.z + size.z - marginZ;
        float yTop = origin.y + size.y + 10f;

        int spawned  = 0;
        int attempts = 0;
        int maxTries = totalSpawn * 40;

        while (spawned < totalSpawn && attempts < maxTries)
        {
            attempts++;
            float rx  = Random.Range(xMin, xMax);
            float rz  = Random.Range(zMin, zMax);
            Ray   ray = new Ray(new Vector3(rx, yTop, rz), Vector3.down);

            if (Physics.Raycast(ray, out RaycastHit hit, size.y + 50f) && hit.normal.y >= 0.7f)
            {
                SpawnOneAt(hit.point + Vector3.up * 0.6f);
                spawned++;
            }
        }

        Debug.Log($"[LevelManager] Spawned {spawned}/{totalSpawn} collectibles di terrain '{ter.name}'.");
    }

    Terrain FindTerrain()
    {
        // Cari berdasarkan nama dulu
        GameObject go = GameObject.Find(terrainName);
        if (go != null)
        {
            Terrain t = go.GetComponent<Terrain>();
            if (t != null) return t;
        }

        // Fallback: ambil terrain aktif pertama
        Terrain[] all = Terrain.activeTerrains;
        if (all.Length > 0)
        {
            Debug.LogWarning($"[LevelManager] Terrain '{terrainName}' tidak ditemukan, pakai '{all[0].name}'.");
            return all[0];
        }

        return null;
    }

    void SpawnOneAt(Vector3 pos)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name              = "CollectiblePoint";
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * 1.2f;

        var mpb = new MaterialPropertyBlock();
        mpb.SetColor("_Color", new Color(1f, 0.85f, 0f));
        go.GetComponent<Renderer>().SetPropertyBlock(mpb);

        var col       = go.GetComponent<SphereCollider>();
        col.isTrigger = true;

        var rb         = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        go.AddComponent<CollectiblePoint>();
    }

    // ── COLLECT ──────────────────────────────────────────────
    public void OnCollect()
    {
        collected++;
        if (audioSource != null && collectClip != null)
            audioSource.PlayOneShot(collectClip);

        GameUIManager.Instance?.UpdateCounter(collected, required);

        if (collected >= required)
            GameUIManager.Instance?.ShowWin();
    }
}
