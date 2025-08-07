using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OllamaAI.Unity.Editor
{
    /// <summary>
    /// Handles build-time processing for Ollama AI package
    /// </summary>
    public class OllamaAIBuildProcessor : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            // Remove editor-only components from build
            var managers = Object.FindObjectsOfType<OllamaAIManager>();
            foreach (var manager in managers)
            {
                // Ensure runtime components are properly configured for build
                if (string.IsNullOrEmpty(manager.ollamaUrl))
                {
                    manager.ollamaUrl = OllamaAIPreferences.OllamaURL;
                }
                if (string.IsNullOrEmpty(manager.defaultModel))
                {
                    manager.defaultModel = OllamaAIPreferences.ModelName;
                }
            }
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            Debug.Log($"Ollama AI package included in build: {report.summary.outputPath}");
        }
    }
}
