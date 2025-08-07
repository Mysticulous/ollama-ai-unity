using UnityEditor;
using UnityEngine;

namespace OllamaAI.Unity.Editor
{
    public static class OllamaAIMenuItems
    {
        [MenuItem("GameObject/Ollama AI/Get & Place Operator", false, 10)]
        public static void CreateGetAndPlaceOperator()
        {
            var go = new GameObject("GetAndPlaceOperator");
            go.AddComponent<GetAndPlaceOperator>();
            
            // Position in scene view
            if (SceneView.lastActiveSceneView != null)
            {
                go.transform.position = SceneView.lastActiveSceneView.camera.transform.position;
            }
            
            Selection.activeGameObject = go;
            Undo.RegisterCreatedObjectUndo(go, "Create Get & Place Operator");
        }

        [MenuItem("GameObject/Ollama AI/AI Manager", false, 11)]
        public static void CreateAIManager()
        {
            var go = new GameObject("OllamaAIManager");
            go.AddComponent<OllamaAIManager>();
            
            Selection.activeGameObject = go;
            Undo.RegisterCreatedObjectUndo(go, "Create Ollama AI Manager");
        }

        [MenuItem("Assets/Ollama AI/Register as AI Asset", false, 2000)]
        public static void RegisterSelectedAsset()
        {
            var selected = Selection.activeGameObject;
            if (selected != null && PrefabUtility.IsPartOfPrefabAsset(selected))
            {
                var assetManager = AssetManager.GetInstance();
                assetManager.RegisterAsset(selected);
                Debug.Log($"Registered {selected.name} as AI asset");
            }
            else
            {
                EditorUtility.DisplayDialog("Invalid Selection", 
                    "Please select a prefab to register as an AI asset.", "OK");
            }
        }

        [MenuItem("Assets/Ollama AI/Register as AI Asset", true)]
        public static bool ValidateRegisterSelectedAsset()
        {
            var selected = Selection.activeGameObject;
            return selected != null && PrefabUtility.IsPartOfPrefabAsset(selected);
        }

        [MenuItem("Tools/Ollama AI/Clear All Placed Objects")]
        public static void ClearAllPlacedObjects()
        {
            var placedObjects = Object.FindObjectsOfType<PlacedObjectData>();
            if (placedObjects.Length == 0)
            {
                EditorUtility.DisplayDialog("No Objects", "No AI-placed objects found in scene.", "OK");
                return;
            }

            if (EditorUtility.DisplayDialog("Clear Placed Objects", 
                $"Are you sure you want to remove {placedObjects.Length} AI-placed objects?", 
                "Yes", "Cancel"))
            {
                foreach (var obj in placedObjects)
                {
                    Undo.DestroyObjectImmediate(obj.gameObject);
                }
                Debug.Log($"Cleared {placedObjects.Length} AI-placed objects");
            }
        }

        [MenuItem("Tools/Ollama AI/Package Settings")]
        public static void OpenPackageSettings()
        {
            OllamaAIWindow.ShowWindow();
        }
    }
}
