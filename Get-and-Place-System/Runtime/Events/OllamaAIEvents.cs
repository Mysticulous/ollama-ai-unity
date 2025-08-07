using UnityEngine;
using UnityEngine.Events;

namespace OllamaAI.Unity.Events
{
    /// <summary>
    /// UnityEvents for Ollama AI system integration
    /// </summary>
    [System.Serializable]
    public class OllamaResponseEvent : UnityEvent<string> { }

    [System.Serializable]
    public class OllamaErrorEvent : UnityEvent<string> { }

    [System.Serializable]
    public class AssetPlacedEvent : UnityEvent<GameObject, string> { }

    [System.Serializable]
    public class PlacementCompleteEvent : UnityEvent<int> { }

    /// <summary>
    /// Event system for Ollama AI operations
    /// </summary>
    public class OllamaAIEventSystem : MonoBehaviour
    {
        [Header("AI Response Events")]
        public OllamaResponseEvent OnAIResponse = new OllamaResponseEvent();
        public OllamaErrorEvent OnAIError = new OllamaErrorEvent();

        [Header("Placement Events")]
        public AssetPlacedEvent OnAssetPlaced = new AssetPlacedEvent();
        public PlacementCompleteEvent OnPlacementComplete = new PlacementCompleteEvent();

        public static OllamaAIEventSystem Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void TriggerAIResponse(string response)
        {
            OnAIResponse?.Invoke(response);
        }

        public void TriggerAIError(string error)
        {
            OnAIError?.Invoke(error);
        }

        public void TriggerAssetPlaced(GameObject asset, string sourcePrompt)
        {
            OnAssetPlaced?.Invoke(asset, sourcePrompt);
        }

        public void TriggerPlacementComplete(int objectCount)
        {
            OnPlacementComplete?.Invoke(objectCount);
        }
    }
}
