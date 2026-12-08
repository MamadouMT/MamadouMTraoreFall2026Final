
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class GrassSpawner : MonoBehaviour
{
    public GameObject[] grassPrefabs;

    public int amountToSpawn = 100;

    public float minScale = 0.8f;
    public float maxScale = 1.2f;

    private GameObject grassParent;

    [ContextMenu("Scatter Grass")]
    public void ScatterGrass()
    {
        Renderer planeRenderer = GetComponent<Renderer>();

        if (planeRenderer == null)
        {
            Debug.LogError("No Renderer found on this Plane!");
            return;
        }

        if (grassPrefabs == null || grassPrefabs.Length == 0)
        {
            Debug.LogError("Add some grass prefabs first!");
            return;
        }

        Transform existingGrass = transform.Find("Generated Grass");

        if (existingGrass != null)
        {
            #if UNITY_EDITOR
            DestroyImmediate(existingGrass.gameObject);
            #else
            Destroy(existingGrass.gameObject);
            #endif
        }

        grassParent = new GameObject("Generated Grass");
        grassParent.transform.SetParent(transform);
        grassParent.transform.localPosition = Vector3.zero;

        Bounds bounds = planeRenderer.bounds;

        for (int i = 0; i < amountToSpawn; i++)
        {
            GameObject prefab = grassPrefabs[Random.Range(0, grassPrefabs.Length)];

            if (prefab == null)
                continue;

            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomZ = Random.Range(bounds.min.z, bounds.max.z);

            Vector3 position = new Vector3(randomX, bounds.max.y, randomZ);

            Quaternion rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

            GameObject grass;

            #if UNITY_EDITOR
            grass = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Undo.RegisterCreatedObjectUndo(grass, "Scatter Grass");
            #else
            grass = Instantiate(prefab);
            #endif

            grass.transform.position = position;
            grass.transform.rotation = rotation;

            float scale = Random.Range(minScale, maxScale);
            grass.transform.localScale *= scale;

            grass.transform.SetParent(grassParent.transform, true);
        }

        Debug.Log("Grass scattered!");
    }
}
