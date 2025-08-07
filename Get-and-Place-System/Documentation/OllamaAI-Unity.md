# Ollama AI Get & Place System Documentation

## Overview

The Ollama AI Get & Place System is a Unity package that enables natural language-driven asset placement in your scenes. By integrating with Ollama's local LLM capabilities, designers and developers can describe placement operations in plain English and have the system intelligently interpret and execute them.

## Architecture

### Core Components

1. **OllamaAIManager**: Singleton manager handling communication with Ollama server
2. **AssetManager**: ScriptableObject-based asset registry with search capabilities
3. **ProjectManager**: Project organization and asset grouping system
4. **GetAndPlaceOperator**: Main placement logic and prompt processing

### Data Flow

1. User enters natural language prompt
2. Prompt is parsed locally to extract asset names and placement instructions
3. Optionally sent to Ollama for enhanced processing
4. Assets are searched in the registry
5. Objects are instantiated and placed according to instructions

## API Documentation

### OllamaAIManager

```csharp
public class OllamaAIManager : MonoBehaviour
{
    public string ollamaUrl { get; set; }
    public string defaultModel { get; set; }
    
    public void SendPrompt(string prompt, System.Action<string> callback = null)
    public event System.Action<string> OnResponseReceived;
    public event System.Action<string> OnError;
}
```

### AssetManager

```csharp
public class AssetManager : ScriptableObject
{
    public void RegisterAsset(GameObject prefab, List<string> tags = null, string description = "")
    public List<AssetData> SearchAssets(string query)
    public GameObject LoadAsset(string path)
}
```

### GetAndPlaceOperator

```csharp
public class GetAndPlaceOperator : MonoBehaviour
{
    public LayerMask groundLayer;
    public bool usePhysicsPlacement;
    public float placementHeight;
    
    public void ProcessPromptAndPlace(string prompt, Vector3 targetPosition)
    public void ClearPlacedObjects()
}
```

## Configuration

### Ollama Setup

1. Install Ollama from [ollama.ai](https://ollama.ai)
2. Run `ollama serve` to start the server
3. Pull desired model: `ollama pull llama3.2`
4. Configure URL in Unity settings (default: `http://localhost:11434`)

### Unity Package Configuration

The package automatically configures itself with:

- Assembly definitions for proper compilation
- Dependencies on Newtonsoft.Json
- Sample scenes and assets
- Comprehensive test coverage

## Best Practices

### Asset Registration

- Use descriptive names for your prefabs
- Add relevant tags (e.g., "furniture", "nature", "vehicles")
- Provide meaningful descriptions
- Organize assets by projects for better management

### Prompt Writing

Effective prompts should include:

- Clear action words ("place", "spawn", "create")
- Specific asset names or categories
- Quantity if desired ("3 trees", "several rocks")
- Placement hints ("randomly", "in a circle", "near the center")

Examples of good prompts:

- "Place 5 trees randomly around the scene"
- "Create a house at coordinates 0,0,0"
- "Spawn 3 rocks in a triangle formation"
- "Add some street lights along the road"

### Performance Considerations

- Register commonly used assets for faster search
- Use physics placement judiciously (can be expensive)
- Clear placed objects when not needed
- Consider batching operations for large scenes

## Troubleshooting

### Common Issues

***Ollama Connection Failed***

- Verify Ollama is running: `ollama serve`
- Check firewall settings
- Confirm URL in Unity settings

***Assets Not Found***

- Ensure assets are registered in the Assets tab
- Check asset names match prompt descriptions
- Verify prefabs exist in project

***Placement Issues***

- Check ground layer mask settings
- Verify physics placement is enabled/disabled as needed
- Ensure target position is valid

### Debug Information

Enable debug logging in the console to see:

- Parsed asset names from prompts
- Placement calculations
- AI responses
- Asset search results

## Extending the System

### Custom Placement Algorithms

Extend `GetAndPlaceOperator` to add custom placement patterns:

```csharp
public void PlaceInFormation(List<AssetData> assets, Vector3 center, string formation)
{
    switch(formation.ToLower())
    {
        case "circle":
            PlaceInCircle(assets, center);
            break;
        case "grid":
            PlaceInGrid(assets, center);
            break;
        // Add custom formations
    }
}
```

### Custom AI Processing

Override prompt processing to add domain-specific logic:

```csharp
protected virtual List<string> ExtractAssetNames(string prompt)
{
    // Add custom parsing logic
    // Call base implementation for standard patterns
    return base.ExtractAssetNames(prompt);
}
```

### Integration with Other Systems

The package is designed to integrate with:

- Terrain systems for ground detection
- Weather systems for context-aware placement  
- Level generation tools
- Version control systems (assets stored as ScriptableObjects)

## Version History

--See CHANGELOG.md for detailed version history and feature additions--
