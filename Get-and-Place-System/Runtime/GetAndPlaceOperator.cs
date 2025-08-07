using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;


namespace OllamaAI.Unity
{
    public class GetAndPlaceOperator : MonoBehaviour
    {
        [Header("Placement Settings")]
        public LayerMask groundLayer = 1;
        public bool usePhysicsPlacement = true;
        public float placementHeight = 0f;
        
        private AssetManager assetManager;
        private List<GameObject> placedObjects = new List<GameObject>();


        private void Start()
        {
            assetManager = AssetManager.GetInstance();
        }


        public void ProcessPromptAndPlace(string prompt, Vector3 targetPosition)
        {
            // Parse the prompt to extract asset names and placement instructions
            var assetNames = ExtractAssetNames(prompt);
            var placementInstructions = ExtractPlacementInstructions(prompt);
            
            foreach (var assetName in assetNames)
            {
                var assets = assetManager.SearchAssets(assetName);
                if (assets.Count > 0)
                {
                    var bestMatch = assets[0]; // Take the best match
                    PlaceAsset(bestMatch, targetPosition, placementInstructions);
                }
            }
        }


        private List<string> ExtractAssetNames(string prompt)
        {
            var assets = new List<string>();
            
            // Simple regex patterns to find asset references
            var patterns = new[]
            {
                @"place\s+(?:a\s+)?(\w+)",
                @"spawn\s+(?:a\s+)?(\w+)",
                @"create\s+(?:a\s+)?(\w+)",
                @"add\s+(?:a\s+)?(\w+)"
            };


            foreach (var pattern in patterns)
            {
                var matches = Regex.Matches(prompt, pattern, RegexOptions.IgnoreCase);
                foreach (Match match in matches)
                {
                    if (match.Groups.Count > 1)
                    {
                        assets.Add(match.Groups[1].Value);
                    }
                }
            }


            return assets;
        }


        private PlacementInstructions ExtractPlacementInstructions(string prompt)
        {
            var instructions = new PlacementInstructions();
            
            // Extract rotation
            if (Regex.IsMatch(prompt, @"rotate|turn|face", RegexOptions.IgnoreCase))
            {
                instructions.randomRotation = true;
            }
            
            // Extract scale
            var scaleMatch = Regex.Match(prompt, @"scale\s+(\d+(?:\.\d+)?)", RegexOptions.IgnoreCase);
            if (scaleMatch.Success)
            {
                float.TryParse(scaleMatch.Groups[1].Value, out instructions.scale);
            }
            
            // Extract quantity
            var quantityMatch = Regex.Match(prompt, @"(\d+)\s+(?:of\s+)?", RegexOptions.IgnoreCase);
            if (quantityMatch.Success)
            {
                int.TryParse(quantityMatch.Groups[1].Value, out instructions.quantity);
            }


            return instructions;
        }


        private void PlaceAsset(AssetData assetData, Vector3 position, PlacementInstructions instructions)
        {
            var prefab = assetManager.LoadAsset(assetData.path);
            if (prefab == null) return;


            for (int i = 0; i < instructions.quantity; i++)
            {
                Vector3 spawnPos = position + Random.insideUnitSphere * 2f * i;
                
                if (usePhysicsPlacement)
                {
                    if (Physics.Raycast(spawnPos + Vector3.up * 10f, Vector3.down, out RaycastHit hit, 20f, groundLayer))
                    {
                        spawnPos = hit.point + Vector3.up * placementHeight;
                    }
                }


                var instance = Instantiate(prefab, spawnPos, Quaternion.identity);
                
                if (instructions.randomRotation)
                {
                    instance.transform.rotation = Random.rotation;
                }
                
                if (instructions.scale != 1f)
                {
                    instance.transform.localScale *= instructions.scale;
                }


                placedObjects.Add(instance);
                
                // Add the PlacedObjectData component for tracking
                var placedData = instance.AddComponent<PlacedObjectData>();
                placedData.sourceAsset = assetData.name;
                placedData.placementTime = System.DateTime.Now.ToString();
            }
        }


        public void ClearPlacedObjects()
        {
            foreach (var obj in placedObjects)
            {
                if (obj != null)
                {
                    DestroyImmediate(obj);
                }
            }
            placedObjects.Clear();
        }
    }


    [System.Serializable]
    public class PlacementInstructions
    {
        public int quantity = 1;
        public float scale = 1f;
        public bool randomRotation = false;
        public Vector3 offset = Vector3.zero;
    }


    public class PlacedObjectData : MonoBehaviour
    {
        public string sourceAsset;
        public string placementTime;
        public string prompt;
    }
}