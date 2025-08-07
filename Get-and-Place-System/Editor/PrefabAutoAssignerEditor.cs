#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[CustomEditor(typeof(AssetPrefabAssigner))]
public class PrefabAutoAssignerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        AssetPrefabAssigner assigner = (AssetPrefabAssigner)target;

        if (GUILayout.Button("Auto Assign Assets From Resources"))
        {
            assigner.enemyPrefabs = LoadPrefabsFromFolder("Enemies");
            assigner.itemPrefabs = LoadPrefabsFromFolder("Items");
            assigner.propPrefabs = LoadPrefabsFromFolder("Props");
            assigner.textureAssets = LoadTexturesFromFolder("Textures");
            assigner.items = GenerateItemData(assigner.itemPrefabs, assigner.textureAssets);

            EditorUtility.SetDirty(assigner);
            Debug.Log("Assets auto-assigned.");
        }
    }

    private List<GameObject> LoadPrefabsFromFolder(string folderName)
    {
        List<GameObject> loadedPrefabs = new List<GameObject>();
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Resources/" + folderName });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
                loadedPrefabs.Add(prefab);
        }

        return loadedPrefabs;
    }

    private List<Texture2D> LoadTexturesFromFolder(string folderName)
    {
        List<Texture2D> textures = new List<Texture2D>();
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/" + folderName });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture != null)
                textures.Add(texture);
        }

        return textures;
    }

    private List<ItemData> GenerateItemData(List<GameObject> itemPrefabs, List<Texture2D> textures)
    {
        List<ItemData> items = new List<ItemData>();
        foreach (var prefab in itemPrefabs)
        {
            var item = new ItemData();
            item.itemName = prefab.name;
            item.rarity = Random.Range(1, 5);
            if (textures.Count > 0)
            {
                Texture2D randomTexture = textures[Random.Range(0, textures.Count)];
                item.icon = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GetAssetPath(randomTexture));
            }
            items.Add(item);
        }
        return items;
    }
}
#endif