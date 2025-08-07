using UnityEditor;
using UnityEngine;
using OllamaAI.Unity.Editor;

namespace OllamaAI.Unity.Editor
{
    public static class OllamaAIPreferences
    {
        
        private const string PREF_OLLAMA_URL = "OllamaAI.OllamaURL";
        private const string PREF_MODEL_NAME = "OllamaAI.ModelName";
        private const string PREF_AUTO_CONNECT = "OllamaAI.AutoConnect";

        public static string OllamaURL
        {
            get => EditorPrefs.GetString(PREF_OLLAMA_URL, OllamaAIPackageInfo.DEFAULT_OLLAMA_URL);
            set => EditorPrefs.SetString(PREF_OLLAMA_URL, value);
        }

        public static string ModelName
        {
            get => EditorPrefs.GetString(PREF_MODEL_NAME, OllamaAIPackageInfo.DEFAULT_MODEL);
            set => EditorPrefs.SetString(PREF_MODEL_NAME, value);
        }

        public static bool AutoConnect
        {
            get => EditorPrefs.GetBool(PREF_AUTO_CONNECT, true);
            set => EditorPrefs.SetBool(PREF_AUTO_CONNECT, value);
        }
    }

    public class OllamaAIPreferencesProvider : SettingsProvider
    {
        public OllamaAIPreferencesProvider(string path, SettingsScope scope = SettingsScope.User)
            : base(path, scope) { }

        public override void OnGUI(string searchContext)
        {
            EditorGUILayout.LabelField("Ollama AI Settings", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            OllamaAIPreferences.OllamaURL = EditorGUILayout.TextField("Ollama URL", OllamaAIPreferences.OllamaURL);
            OllamaAIPreferences.ModelName = EditorGUILayout.TextField("Model Name", OllamaAIPreferences.ModelName);
            OllamaAIPreferences.AutoConnect = EditorGUILayout.Toggle("Auto Connect", OllamaAIPreferences.AutoConnect);

            EditorGUILayout.Space();
            if (GUILayout.Button("Reset to Defaults"))
            {
                OllamaAIPreferences.OllamaURL = OllamaAIPackageInfo.DEFAULT_OLLAMA_URL;
                OllamaAIPreferences.ModelName = OllamaAIPackageInfo.DEFAULT_MODEL;
                OllamaAIPreferences.AutoConnect = true;
                EditorUtility.DisplayDialog("Settings Reset", "Ollama AI settings have been reset to defaults.", "OK");
            }
        }
        [SettingsProvider]
        public static SettingsProvider CreateOllamaAIPreferencesProvider()
        {
            return new OllamaAIPreferencesProvider("Preferences/Ollama AI", SettingsScope.User);
        }
    }
}
        