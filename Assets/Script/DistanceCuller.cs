using UnityEngine;
using System.Collections;

public class DistanceCuller : MonoBehaviour
{
    public Transform player;
    public float cullDistance = 100f;
    public float checkInterval = 0.25f;

    private Renderer[] allRenderers;
    private Transform[] allTransforms;
    private float cullSqr;

    void Start()
    {
        cullSqr = cullDistance * cullDistance;

        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Kumpulkan semua renderer sekali saja
        // Exclude UI renderer (layer 5)
        var list = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (r.gameObject.layer != 5) // bukan UI
                list.Add(r);
        }

        allRenderers = list.ToArray();
        allTransforms = new Transform[allRenderers.Length];
        for (int i = 0; i < allRenderers.Length; i++)
            allTransforms[i] = allRenderers[i].transform;

        StartCoroutine(CullLoop());
    }

    IEnumerator CullLoop()
    {
        WaitForSeconds wait = new WaitForSeconds(checkInterval);

        while (true)
        {
            yield return wait;

            if (player == null) continue;

            Vector3 playerPos = player.position;
            int count = allRenderers.Length;

            for (int i = 0; i < count; i++)
            {
                if (allRenderers[i] == null) continue;

                bool visible = (allTransforms[i].position - playerPos).sqrMagnitude <= cullSqr;

                // Hanya ubah kalau state berbeda (hindari property write yang tidak perlu)
                if (allRenderers[i].enabled != visible)
                    allRenderers[i].enabled = visible;
            }
        }
    }
}
