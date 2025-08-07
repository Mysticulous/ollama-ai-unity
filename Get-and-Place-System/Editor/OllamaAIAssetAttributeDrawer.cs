using UnityEditor;
using UnityEngine;
using OllamaAI.Unity;

namespace OllamaAI.Unity.Editor
{
    [CustomPropertyDrawer(typeof(OllamaAIAssetAttribute))]
    public class OllamaAIAssetAttributeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var aiAttribute = attribute as OllamaAIAssetAttribute;
            
            EditorGUI.BeginProperty(position, label, property);
            
            // Add visual indicator for AI assets
            var originalColor = GUI.backgroundColor;
            GUI.backgroundColor = Color.cyan;
            
            EditorGUI.PropertyField(position, property, new GUIContent(label.text + " (AI Asset)"));
            
            GUI.backgroundColor = originalColor;
            
            EditorGUI.EndProperty();
        }
    }

    [CustomEditor(typeof(OllamaAIAsset))]
    public class OllamaAIAssetEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            var asset = (OllamaAIAsset)target;
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Register with AI System"))
            {
                var assetManager = AssetManager.GetInstance();
                var prefabPath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(asset.gameObject);
                
                if (!string.IsNullOrEmpty(prefabPath))
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                    assetManager.RegisterAsset(prefab, new System.Collections.Generic.List<string>(asset.Tags), asset.Description);
                    EditorUtility.DisplayDialog("Registration Complete", $"Registered {asset.name} with AI system", "OK");
                }
                else
                {
                    EditorUtility.DisplayDialog("Registration Failed", "Object must be a prefab to register with AI system", "OK");
                }
            }
        }
    }
}
