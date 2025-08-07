using UnityEditor;
using UnityEngine;
using OllamaAI.Unity.Configuration;

namespace OllamaAI.Unity.Editor
{
    [CustomEditor(typeof(OllamaAIConfig))]
    public class OllamaAIConfigEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            GUILayout.Space(20);
            
            var config = (OllamaAIConfig)target;
            
            if (GUILayout.Button("Test Ollama Connection"))
            {
                TestConnection(config);
            }
            
            if (GUILayout.Button("Create Default Config in Resources"))
            {
                CreateDefaultConfig();
            }
            
            if (GUILayout.Button("Reset to Defaults"))
            {
                ResetToDefaults(config);
            }
        }

        private void TestConnection(OllamaAIConfig config)
        {
            var manager = FindObjectOfType<OllamaAIManager>();
            if (manager == null)
            {
                var go = new GameObject("Temp OllamaAI Manager");
                manager = go.AddComponent<OllamaAIManager>();
            }

            manager.ollamaUrl = config.ollamaUrl;
            manager.defaultModel = config.defaultModel;
            
            manager.SendPrompt("Test connection", response => {
                EditorUtility.DisplayDialog("Connection Test", "Connection successful!", "OK");
                if (manager.name == "Temp OllamaAI Manager")
                {
                    DestroyImmediate(manager.gameObject);
                }
            });
        }

        private void CreateDefaultConfig()
        {
            var resourcesPath = "Assets/Resources";
            if (!AssetDatabase.IsValidFolder(resourcesPath))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }

            var config = CreateInstance<OllamaAIConfig>();
            AssetDatabase.CreateAsset(config, "Assets/Resources/OllamaAIConfig.asset");
            AssetDatabase.SaveAssets();
            
            EditorUtility.DisplayDialog("Config Created", "Default configuration created in Resources folder", "OK");
        }

        private void ResetToDefaults(OllamaAIConfig config)
        {
            config.ollamaUrl = "http://localhost:11434";
            config.defaultModel = "llama3.2";
            config.requestTimeout = 30f;
            config.maxRetries = 3;
            config.defaultGroundLayer = 1;
            config.usePhysicsPlacement = true;
            config.defaultPlacementHeight = 0f;
            config.defaultSpacing = 2f;
            
            EditorUtility.SetDirty(config);
        }
    }
}