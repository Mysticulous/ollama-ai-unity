using UnityEngine;

namespace OllamaAI.Unity.Configuration
{
    /// <summary>
    /// Scriptable Object configuration for Ollama AI system
    /// </summary>
    [CreateAssetMenu(fileName = "OllamaAIConfig", menuName = "Ollama AI/Configuration", order = 1)]
    public class OllamaAIConfig : ScriptableObject
    {
        [Header("Connection Settings")]
        public string ollamaUrl = "http://localhost:11434";
        public string defaultModel = "llama3.2";
        public float requestTimeout = 30f;
        public int maxRetries = 3;

        [Header("Placement Settings")]
        public LayerMask defaultGroundLayer = 1;
        public bool usePhysicsPlacement = true;
        public float defaultPlacementHeight = 0f;
        public float defaultSpacing = 2f;

        [Header("Asset Management")]
        public bool autoRegisterAssets = true;
        public string[] autoRegisterTags = { "ai_", "ollama_", "smart_" };
        public int maxAssetsPerCategory = 100;

        [Header("Performance")]
        public int maxConcurrentRequests = 5;
        public bool enableDebugLogging = true;
        public bool cacheResponses = true;

        private static OllamaAIConfig _instance;
        public static OllamaAIConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<OllamaAIConfig>("OllamaAIConfig");
                    if (_instance == null)
                    {
                        _instance = CreateInstance<OllamaAIConfig>();
                        Debug.LogWarning("No OllamaAIConfig found in Resources. Using default configuration.");
                    }
                }
                return _instance;
            }
        }
    }
}
