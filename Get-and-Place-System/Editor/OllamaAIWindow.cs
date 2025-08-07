using UnityEngine;
using UnityEditor;
using System.Collections.Generic;


namespace OllamaAI.Unity.Editor
{
    public class OllamaAIWindow : EditorWindow
    {
        private string promptText = "";
        private Vector2 scrollPosition;
        private ProjectManager projectManager;
        private AssetManager assetManager;
        private GetAndPlaceOperator placeOperator;
        
        private int selectedTab = 0;
        private string[] tabNames = { "AI Prompt", "Projects", "Assets", "Settings" };
        
        // Settings
        private string ollamaUrl = "http://localhost:11434";
        private string modelName = "llama3.2";
        
        [MenuItem("Window/Ollama AI/Get & Place System")]
        public static void ShowWindow()
        {
            var window = GetWindow<OllamaAIWindow>("Ollama AI System");
            window.minSize = new Vector2(400, 500);
        }


        private void OnEnable()
        {
            projectManager = ProjectManager.GetInstance();
            assetManager = AssetManager.GetInstance();
            
            // Find or create the GetAndPlaceOperator
            var operatorGO = GameObject.Find("GetAndPlaceOperator");
            if (operatorGO == null)
            {
                operatorGO = new GameObject("GetAndPlaceOperator");
                placeOperator = operatorGO.AddComponent<GetAndPlaceOperator>();
            }
            else
            {
                placeOperator = operatorGO.GetComponent<GetAndPlaceOperator>();
                if (placeOperator == null)
                {
                    placeOperator = operatorGO.AddComponent<GetAndPlaceOperator>();
                }
            }
        }


        private void OnGUI()
        {
            GUILayout.BeginVertical();
            
            // Tab selection
            selectedTab = GUILayout.Toolbar(selectedTab, tabNames);
            
            scrollPosition = GUILayout.BeginScrollView(scrollPosition);
            
            switch (selectedTab)
            {
                case 0:
                    DrawPromptTab();
                    break;
                case 1:
                    DrawProjectsTab();
                    break;
                case 2:
                    DrawAssetsTab();
                    break;
                case 3:
                    DrawSettingsTab();
                    break;
            }
            
            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }


        private void DrawPromptTab()
        {
            GUILayout.Label("AI-Powered Get & Place", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            GUILayout.Label("Enter your prompt:");
            promptText = GUILayout.TextArea(promptText, GUILayout.Height(100));
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Process Prompt", GUILayout.Height(30)))
            {
                ProcessPrompt();
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Clear Placed Objects"))
            {
                if (placeOperator != null)
                {
                    placeOperator.ClearPlacedObjects();
                }
            }
            
            GUILayout.Space(20);
            DrawPromptExamples();
        }


        private void DrawPromptExamples()
        {
            GUILayout.Label("Example Prompts:", EditorStyles.boldLabel);
            
            var examples = new[]
            {
                "Place 5 trees randomly in the scene",
                "Create a house at the center with scale 2",
                "Spawn 3 rocks near the player",
                "Add a car rotated towards the camera"
            };
            
            foreach (var example in examples)
            {
                if (GUILayout.Button(example, EditorStyles.miniButton))
                {
                    promptText = example;
                }
            }
        }


        private void DrawProjectsTab()
        {
            GUILayout.Label("Project Management", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            // Create new project section
            GUILayout.Label("Create New Project:");
            var newProjectName = EditorGUILayout.TextField("Project Name", "");
            var newProjectDesc = EditorGUILayout.TextField("Description", "");
            
            if (GUILayout.Button("Create Project") && !string.IsNullOrEmpty(newProjectName))
            {
                projectManager.CreateProject(newProjectName, newProjectDesc);
            }
            
            GUILayout.Space(20);
            
            // List existing projects
            GUILayout.Label("Existing Projects:", EditorStyles.boldLabel);
            
            foreach (var project in projectManager.Projects)
            {
                GUILayout.BeginHorizontal("box");
                GUILayout.BeginVertical();
                
                GUILayout.Label(project.projectName, EditorStyles.boldLabel);
                GUILayout.Label(project.description, EditorStyles.miniLabel);
                GUILayout.Label($"Assets: {project.assetPaths.Count}", EditorStyles.miniLabel);
                
                GUILayout.EndVertical();
                
                if (GUILayout.Button("Delete", GUILayout.Width(60)))
                {
                    projectManager.RemoveProject(project.projectName);
                }
                
                GUILayout.EndHorizontal();
            }
        }


        private void DrawAssetsTab()
        {
            GUILayout.Label("Asset Management", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            // Asset registration section
            var selectedObject = Selection.activeGameObject;
            if (selectedObject != null && PrefabUtility.IsPartOfPrefabAsset(selectedObject))
            {
                GUILayout.Label($"Selected: {selectedObject.name}");
                var tags = EditorGUILayout.TextField("Tags (comma separated)", "");
                var description = EditorGUILayout.TextField("Description", "");
                
                if (GUILayout.Button("Register Asset"))
                {
                    var tagList = new List<string>();
                    if (!string.IsNullOrEmpty(tags))
                    {
                        tagList.AddRange(tags.Split(','));
                    }
                    
                    assetManager.RegisterAsset(selectedObject, tagList, description);
                }
            }
            else
            {
                GUILayout.Label("Select a prefab to register it as an asset.");
            }
            
            GUILayout.Space(20);
            
            // List registered assets
            GUILayout.Label("Registered Assets:", EditorStyles.boldLabel);
            
            foreach (var asset in assetManager.Assets)
            {
                GUILayout.BeginHorizontal("box");
                
                if (asset.preview != null)
                {
                    GUILayout.Label(asset.preview, GUILayout.Width(50), GUILayout.Height(50));
                }
                
                GUILayout.BeginVertical();
                GUILayout.Label(asset.name, EditorStyles.boldLabel);
                GUILayout.Label(asset.description, EditorStyles.miniLabel);
                GUILayout.Label($"Tags: {string.Join(", ", asset.tags)}", EditorStyles.miniLabel);
                GUILayout.EndVertical();
                
                GUILayout.EndHorizontal();
            }
        }


        private void DrawSettingsTab()
        {
            GUILayout.Label("Ollama Configuration", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            ollamaUrl = EditorGUILayout.TextField("Ollama URL", ollamaUrl);
            modelName = EditorGUILayout.TextField("Model Name", modelName);
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Test Connection"))
            {
                TestOllamaConnection();
            }
            
            GUILayout.Space(20);
            
            GUILayout.Label("Placement Settings", EditorStyles.boldLabel);
            
            if (placeOperator != null)
            {
                placeOperator.groundLayer = EditorGUILayout.LayerField("Ground Layer", placeOperator.groundLayer);
                placeOperator.usePhysicsPlacement = EditorGUILayout.Toggle("Use Physics Placement", placeOperator.usePhysicsPlacement);
                placeOperator.placementHeight = EditorGUILayout.FloatField("Placement Height", placeOperator.placementHeight);
            }
        }


        private void ProcessPrompt()
        {
            if (string.IsNullOrEmpty(promptText)) return;
            
            // Get the scene view camera position as target
            var sceneView = SceneView.lastActiveSceneView;
            Vector3 targetPosition = Vector3.zero;
            
            if (sceneView != null)
            {
                targetPosition = sceneView.camera.transform.position + sceneView.camera.transform.forward * 5f;
            }
            
            // Process the prompt directly for now
            if (placeOperator != null)
            {
                placeOperator.ProcessPromptAndPlace(promptText, targetPosition);
            }
            
            // Optionally send to Ollama for enhanced processing
            var aiManager = OllamaAIManager.Instance;
            if (aiManager != null)
            {
                aiManager.SendPrompt($"Analyze this Unity scene placement request and provide structured placement instructions: {promptText}", 
                    response => {
                        Debug.Log($"AI Response: {response}");
                        // Process AI response for more sophisticated operations
                    });
            }
        }


        private void TestOllamaConnection()
        {
            var aiManager = OllamaAIManager.Instance;
            if (aiManager != null)
            {
                aiManager.SendPrompt("Hello, this is a test connection.", 
                    response => {
                        EditorUtility.DisplayDialog("Connection Test", $"Success! Response: {response}", "OK");
                    });
            }
            else
            {
                EditorUtility.DisplayDialog("Connection Test", "OllamaAIManager not found in scene!", "OK");
            }
        }
    }
}