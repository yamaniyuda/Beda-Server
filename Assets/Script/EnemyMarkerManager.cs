using UnityEngine;

public class EnemyMarkerManager : MonoBehaviour
{
    [Header("Settings")]
    public GameObject arrowPrefab; 
    public Vector3 offset = new Vector3(0, 0.5f, 0); 
    public string targetTag = "Stone Enemy";

    void Start()
    {
        ApplyMarkers();
    }

    public void ApplyMarkers()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(targetTag);
        GameSettings.TotalEnemies = enemies.Length;
        GameSettings.CollectedEnemies = 0; 
        
        foreach (GameObject enemy in enemies)
        {
            if (enemy.transform.Find("EnemyIndicator") != null) continue;

            GameObject arrow;
            if (arrowPrefab != null)
            {
                arrow = Instantiate(arrowPrefab);
            }
            else
            {
                arrow = CreateProceduralArrow();
            }

            arrow.name = "EnemyIndicator";
            arrow.transform.SetParent(enemy.transform);
            arrow.transform.localScale = new Vector3(0.2f, 0.3f, 0.2f); 

            // LOGIKA BARU: Cari puncak tertinggi dari model 3D musuh
            Renderer rend = enemy.GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                // Taruh di titik tertinggi (max bounds) + sedikit offset
                arrow.transform.position = new Vector3(rend.bounds.center.x, rend.bounds.max.y + offset.y, rend.bounds.center.z);
            }
            else
            {
                // Fallback jika tidak ada renderer
                arrow.transform.localPosition = offset;
            }
            
            if (arrow.GetComponent<FloatingIndicator>() == null)
            {
                arrow.AddComponent<FloatingIndicator>();
            }
        }
    }

    // Fungsi sakti untuk membangun model 3D Panah tanpa aset tambahan
    GameObject CreateProceduralArrow()
    {
        GameObject obj = new GameObject("ProceduralArrow");
        MeshFilter mf = obj.AddComponent<MeshFilter>();
        MeshRenderer mr = obj.AddComponent<MeshRenderer>();

        // Membuat Mesh Piramida Terbalik
        Mesh mesh = new Mesh();
        mesh.vertices = new Vector3[] {
            new Vector3(0, 0, 0),          // Titik bawah (ujung panah)
            new Vector3(-0.5f, 1f, 0.5f),  // Atas kiri belakang
            new Vector3(0.5f, 1f, 0.5f),   // Atas kanan belakang
            new Vector3(0.5f, 1f, -0.5f),  // Atas kanan depan
            new Vector3(-0.5f, 1f, -0.5f)  // Atas kiri depan
        };

        mesh.triangles = new int[] {
            0, 2, 1, // Sisi belakang
            0, 3, 2, // Sisi kanan
            0, 4, 3, // Sisi depan
            0, 1, 4, // Sisi kiri
            1, 2, 3, 1, 3, 4 // Tutup atas
        };

        mesh.RecalculateNormals();
        mf.mesh = mesh;

        // Beri warna kuning mengkilap (URP compatible)
        Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpShader == null) urpShader = Shader.Find("Standard"); // Fallback

        mr.material = new Material(urpShader);
        mr.material.color = new Color(1f, 0.85f, 0f); 
        mr.material.SetColor("_BaseColor", new Color(1f, 0.85f, 0f));
        mr.material.EnableKeyword("_EMISSION");
        mr.material.SetColor("_EmissionColor", new Color(0.4f, 0.3f, 0f));

        return obj;
    }
}
