using System.Collections.Generic;
using UnityEngine;
using System.Linq;


namespace OllamaAI.Unity
{
    [System.Serializable]
    public class AssetData
    {
        public string name;
        public string path;
        public string type;
        public List<string> tags = new List<string>();
        public string description;
        public Texture2D preview;
    }


    public class AssetManager : ScriptableObject
    {
        [SerializeField]
        private List<AssetData> assets = new List<AssetData>();
        
        public List<AssetData> Assets => assets;


        public void RegisterAsset(GameObject prefab, List<string> tags = null, string description = "")
        {
            string path = UnityEditor.AssetDatabase.GetAssetPath(prefab);
            
            var assetData = new AssetData
            {
                name = prefab.name,
                path = path,
                type = "Prefab",
                tags = tags ?? new List<string>(),
                description = description,
                preview = UnityEditor.AssetPreview.GetAssetPreview(prefab)
            };
            
            assets.RemoveAll(a => a.path == path); // Remove duplicates
            assets.Add(assetData);
            SaveData();
        }


        public List<AssetData> SearchAssets(string query)
        {
            query = query.ToLower();
            return assets.Where(a => 
                a.name.ToLower().Contains(query) ||
                a.description.ToLower().Contains(query) ||
                a.tags.Any(t => t.ToLower().Contains(query))
            ).ToList();
        }


        public GameObject LoadAsset(string path)
        {
            return UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }


        private void SaveData()
        {
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();
        }


        public static AssetManager GetInstance()
        {
            string path = "Assets/OllamaAI/Data/AssetManager.asset";
            var instance = UnityEditor.AssetDatabase.LoadAssetAtPath<AssetManager>(path);
            
            if (instance == null)
            {
                instance = CreateInstance<AssetManager>();
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                UnityEditor.AssetDatabase.CreateAsset(instance, path);
                UnityEditor.AssetDatabase.SaveAssets();
            }
            
            return instance;
        }
    }
}