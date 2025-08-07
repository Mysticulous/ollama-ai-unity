using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ItemData
{
    public string itemName;
    public Sprite icon;
    public int rarity; // 1=Common, 2=Uncommon, etc.
}

public class AssetPrefabAssigner : MonoBehaviour
{
    [Header("Prefab Categories")]
    public List<GameObject> enemyPrefabs;
    public List<GameObject> itemPrefabs;
    public List<GameObject> propPrefabs;

    [Header("Textures (e.g. icons, material visuals)")]
    public List<Texture2D> textureAssets;

    [Header("Item Metadata")]
    public List<ItemData> items;

    [Header("Placement Parameters")]
    public int spawnCount = 10;
    public Vector3 spawnAreaSize = new Vector3(50, 0, 50);
    public float yOffset = 0.5f;

    void Start()
    {
        SpawnAssets(enemyPrefabs, "Enemies");
        SpawnAssets(itemPrefabs, "Items");
        SpawnAssets(propPrefabs, "Props");
    }

    void SpawnAssets(List<GameObject> prefabs, string label)
    {
        if (prefabs == null || prefabs.Count == 0)
        {
            Debug.LogWarning($"No prefabs assigned for {label}");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject prefab = prefabs[Random.Range(0, prefabs.Count)];
            Vector3 position = transform.position + new Vector3(
                Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
                yOffset,
                Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
            );

            GameObject instance = Instantiate(prefab, position, Quaternion.identity);
            AssignRandomTexture(instance);
        }
    }

    void AssignRandomTexture(GameObject go)
    {
        if (textureAssets == null || textureAssets.Count == 0) return;

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = renderer.material;
            mat.mainTexture = textureAssets[Random.Range(0, textureAssets.Count)];
        }
    }
}