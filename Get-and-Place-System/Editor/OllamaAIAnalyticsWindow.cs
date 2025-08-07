using UnityEditor;
using UnityEngine;
using OllamaAI.Unity.Analytics;

namespace OllamaAI.Unity.Editor
{
    public class OllamaAIAnalyticsWindow : EditorWindow
    {
        private Vector2 scrollPosition;

        [MenuItem("Window/Ollama AI/Analytics")]
        public static void ShowWindow()
        {
            GetWindow<OllamaAIAnalyticsWindow>("Ollama AI Analytics");
        }

        private void OnGUI()
        {
            var stats = OllamaAIAnalytics.GetStats();
            
            GUILayout.Label("Ollama AI Usage Analytics", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            scrollPosition = GUILayout.BeginScrollView(scrollPosition);
            
            // General Stats
            EditorGUILayout.LabelField("General Statistics", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Total Prompts: {stats.totalPrompts}");
            EditorGUILayout.LabelField($"Successful Placements: {stats.successfulPlacements}");
            EditorGUILayout.LabelField($"Failed Placements: {stats.failedPlacements}");
            EditorGUILayout.LabelField($"Success Rate: {GetSuccessRate(stats):F1}%");
            EditorGUILayout.LabelField($"Average Response Time: {stats.averageResponseTime:F2}s");
            
            GUILayout.Space(20);
            
            // Popular Assets
            EditorGUILayout.LabelField("Popular Assets", EditorStyles.boldLabel);
            foreach (var asset in stats.popularAssets)
            {
                EditorGUILayout.LabelField($"{asset.Key}: {asset.Value} uses");
            }
            
            GUILayout.Space(20);
            
            // Command Types
            EditorGUILayout.LabelField("Command Types", EditorStyles.boldLabel);
            foreach (var command in stats.commandTypes)
            {
                EditorGUILayout.LabelField($"{command.Key}: {command.Value} uses");
            }
            
            GUILayout.EndScrollView();
            
            GUILayout.Space(20);
            
            if (GUILayout.Button("Reset Analytics"))
            {
                if (EditorUtility.DisplayDialog("Reset Analytics", 
                    "Are you sure you want to reset all analytics data?", "Yes", "Cancel"))
                {
                    OllamaAIAnalytics.ResetStats();
                }
            }
        }

        private float GetSuccessRate(OllamaAIAnalytics.UsageStats stats)
        {
            var total = stats.successfulPlacements + stats.failedPlacements;
            return total > 0 ? (stats.successfulPlacements / (float)total) * 100f : 0f;
        }
    }
}
