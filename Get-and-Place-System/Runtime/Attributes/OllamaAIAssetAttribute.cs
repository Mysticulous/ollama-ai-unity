using System;
using UnityEngine;

namespace OllamaAI.Unity
{
    /// <summary>
    /// Attribute to mark assets for automatic AI registration
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class OllamaAIAssetAttribute : PropertyAttribute
    {
        public string[] Tags { get; }
        public string Description { get; }
        public bool AutoRegister { get; }

        public OllamaAIAssetAttribute(params string[] tags)
        {
            Tags = tags;
            AutoRegister = true;
        }

        public OllamaAIAssetAttribute(string description, params string[] tags)
        {
            Description = description;
            Tags = tags;
            AutoRegister = true;
        }
    }

    /// <summary>
    /// Component to mark GameObjects for AI asset management
    /// </summary>
    [System.Serializable]
    public class OllamaAIAsset : MonoBehaviour
    {
        [SerializeField] private string[] tags = new string[0];
        [SerializeField] private string description = "";
        [SerializeField] private bool autoRegister = true;

        public string[] Tags => tags;
        public string Description => description;
        public bool AutoRegister => autoRegister;

        private void Reset()
        {
            // Auto-populate tags based on GameObject name
            var name = gameObject.name.ToLower();
            var autoTags = new System.Collections.Generic.List<string>();

            if (name.Contains("tree") || name.Contains("plant")) autoTags.Add("nature");
            if (name.Contains("house") || name.Contains("building")) autoTags.Add("building");
            if (name.Contains("car") || name.Contains("vehicle")) autoTags.Add("vehicle");
            if (name.Contains("rock") || name.Contains("stone")) autoTags.Add("terrain");

            tags = autoTags.ToArray();
        }
    }
}
