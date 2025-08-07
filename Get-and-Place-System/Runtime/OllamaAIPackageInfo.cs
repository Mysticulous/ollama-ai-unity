using UnityEngine;

namespace OllamaAI.Unity
{
    /// <summary>
    /// Contains package information and constants
    /// </summary>
    public static class OllamaAIPackageInfo
    {
        public const string PACKAGE_NAME = "com.yourcompany.ollama-ai-unity";
        public const string VERSION = "1.0.0";
        public const string DISPLAY_NAME = "Ollama AI Get & Place System";
        
        public const string DEFAULT_OLLAMA_URL = "http://localhost:11434";
        public const string DEFAULT_MODEL = "llama3.2";
        
        public const string MENU_PATH = "Window/Ollama AI/";
        public const string ASSETS_PATH = "Assets/OllamaAI/Data/";
        
        // Editor paths
        public const string EDITOR_RESOURCES_PATH = "Packages/com.yourcompany.ollama-ai-unity/Editor Default Resources/";
    }
}
