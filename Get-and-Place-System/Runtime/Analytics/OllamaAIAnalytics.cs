using UnityEngine;
using System.Collections.Generic;

namespace OllamaAI.Unity.Analytics
{
    /// <summary>
    /// Analytics and usage tracking for Ollama AI system
    /// </summary>
    public class OllamaAIAnalytics : MonoBehaviour
    {
        [System.Serializable]
        public class UsageStats
        {
            public int totalPrompts;
            public int successfulPlacements;
            public int failedPlacements;
            public float averageResponseTime;
            public Dictionary<string, int> popularAssets = new Dictionary<string, int>();
            public Dictionary<string, int> commandTypes = new Dictionary<string, int>();
        }

        private static UsageStats stats = new UsageStats();
        private static List<float> responseTimes = new List<float>();

        public static void RecordPrompt(string prompt)
        {
            stats.totalPrompts++;
            
            // Track command types
            var commandType = ExtractCommandType(prompt);
            if (stats.commandTypes.ContainsKey(commandType))
                stats.commandTypes[commandType]++;
            else
                stats.commandTypes[commandType] = 1;
        }

        public static void RecordSuccessfulPlacement(string assetName)
        {
            stats.successfulPlacements++;
            
            if (stats.popularAssets.ContainsKey(assetName))
                stats.popularAssets[assetName]++;
            else
                stats.popularAssets[assetName] = 1;
        }

        public static void RecordFailedPlacement()
        {
            stats.failedPlacements++;
        }

        public static void RecordResponseTime(float time)
        {
            responseTimes.Add(time);
            if (responseTimes.Count > 100) // Keep only last 100 response times
            {
                responseTimes.RemoveAt(0);
            }
            
            // Calculate average
            float total = 0;
            foreach (var t in responseTimes)
                total += t;
            stats.averageResponseTime = total / responseTimes.Count;
        }

        public static UsageStats GetStats()
        {
            return stats;
        }

        public static void ResetStats()
        {
            stats = new UsageStats();
            responseTimes.Clear();
        }

        private static string ExtractCommandType(string prompt)
        {
            prompt = prompt.ToLower();
            if (prompt.Contains("place")) return "place";
            if (prompt.Contains("spawn")) return "spawn";
            if (prompt.Contains("create")) return "create";
            if (prompt.Contains("remove")) return "remove";
            return "other";
        }
    }
}
