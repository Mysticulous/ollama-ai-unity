using UnityEngine;
using UnityEditor;


namespace OllamaAI.Unity.Editor
{
    [CustomEditor(typeof(PlacedObjectData))]
    public class PlacedObjectInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            var placedData = (PlacedObjectData)target;
            
            GUILayout.Space(10);
            GUILayout.Label("Ollama AI Placement Info", EditorStyles.boldLabel);
            
            EditorGUILayout.LabelField("Source Asset", placedData.sourceAsset);
            EditorGUILayout.LabelField("Placed At", placedData.placementTime);
            
            if (!string.IsNullOrEmpty(placedData.prompt))
            {
                EditorGUILayout.LabelField("Original Prompt", placedData.prompt);
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Remove Object"))
            {
                DestroyImmediate(placedData.gameObject);
            }
        }
    }
}