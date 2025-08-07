# Ollama AI Get & Place System for Unity

    An intelligent asset placement system that uses Ollama AI to understand natural language commands and automatically place objects in your Unity scenes.

## Features

    - **Natural Language Processing**: Describe what you want to place using plain English
    - **Smart Asset Management**: Tag-based asset organization and search
    - **Project Management**: Organize assets by projects
    - **Physics-Aware Placement**: Automatic ground detection and physics-based positioning
    - **Batch Operations**: Place multiple objects with single commands
    - **Inspector Integration**: Track AI-placed objects with metadata

## Requirements

    - Unity 2021.3 or later
    - Ollama installed and running locally
    - Newtonsoft.Json package (automatically installed)

## Installation

### Via Package Manager (Recommended)

    1. Open Unity Package Manager
    2. Click "+" and select "Add package from git URL"
    3. Enter: `https://github.com/yourcompany/ollama-ai-unity.git`

### Manual Installation

    1. Download the package files
    2. Copy to your project's `Packages` folder
    3. Unity will automatically import the package

## Quick Start

    1. **Install Ollama**: Download and install Ollama from [ollama.ai](https://ollama.ai)
    2. **Start Ollama**: Run `ollama serve` in your terminal
    3. **Pull a model**: Run `ollama pull llama3.2` (or your preferred model)
    4. **Open the window**: In Unity, go to `Window > Ollama AI > Get & Place System`
    5. **Register assets**: In the Assets tab, select prefabs and register them
    6. **Start placing**: Use natural language in the AI Prompt tab!

## Example Commands

    - "Place 5 trees randomly in the scene"
    - "Create a house at the center with scale 2"
    - "Spawn 3 rocks near the player"
    - "Add a car rotated towards the camera"

## Configuration

    Configure Ollama connection in the Settings tab:

        - **Ollama URL**: Default is `http://localhost:11434`
        - **Model Name**: Default is `llama3.2`
        - **Ground Layer**: Layer mask for physics placement
        - **Use Physics Placement**: Enable/disable automatic ground detection

## API Reference

### Core Classes

    - `OllamaAIManager`: Handles AI communication
    - `ProjectManager`: Manages project collections
    - `AssetManager`: Handles asset registration and search
    - `GetAndPlaceOperator`: Processes placement operations

### Events

    - `OllamaAIManager.OnResponseReceived`: Fired when AI responds
    - `OllamaAIManager.OnError`: Fired on connection errors

## Troubleshooting

**Connection Issues**:

- Ensure Ollama is running: `ollama serve`
- Check the Ollama URL in Settings tab
- Verify your model is installed: `ollama list`

**Assets Not Found**:

- Register your prefabs in the Assets tab
- Use descriptive tags for better search results
- Check asset names match your prompt descriptions

## License

MIT License - see LICENSE.md for details

## Support

For issues and feature requests, please visit our [GitHub repository](https://github.com/yourcompany/ollama-ai-unity).

// COMPLETE UNITY PACKAGE FOLDER STRUCTURE:

📁 com.yourcompany.ollama-ai-unity/
├── 📄 package.json                    # Package manifest (already included)
├── 📄 README.md                       # Package documentation (already included)
├── 📄 CHANGELOG.md                    # Version history (already included)
├── 📄 LICENSE.md                      # License file (already included)
│
├── 📁 Runtime/                        # Runtime scripts folder
│   ├── 📄 OllamaAI.Runtime.asmdef     # Assembly definition (already included)
│   ├── 📄 OllamaAIManager.cs         # Main AI manager (already included)
│   ├── 📄 ProjectManager.cs          # Project management (already included)
│   ├── 📄 AssetManager.cs            # Asset management (already included)
│   └── 📄 GetAndPlaceOperator.cs     # Placement logic (already included)
│
├── 📁 Editor/                         # Editor-only scripts
│   ├── 📄 OllamaAI.Editor.asmdef     # Editor assembly definition (already included)
│   ├── 📄 OllamaAIWindow.cs          # Main editor window (already included)
│   └── 📄 OllamaAIInspector.cs       # Custom inspector (already included)
│
├── 📁 Tests/                          # Unit tests
│   ├── 📁 Runtime/
│   │   ├── 📄 OllamaAI.Tests.asmdef   # Test assembly definition (already included)
│   │   └── 📄 OllamaAITests.cs        # Test cases (already included)
│   └── 📁 Editor/
│       └── 📄 EditorTests.cs          # Editor tests (NEW - see below)
│
├── 📁 Documentation~/               # Package documentation
│   └── 📄 OllamaAI-Unity.md         # Detailed documentation (already included)
│
├── 📁 Samples~/                      # Sample content
│   └── 📁 BasicSetup/
│       ├── 📄 README.md               # Sample documentation (already included)
│       ├── 📁 Scenes/
│       │   └── 📄 SampleScene.unity   # Example scene (NEW - see below)
│       ├── 📁 Prefabs/
│       │   ├── 📄 BasicCube.prefab    # Example prefabs (NEW)
│       │   ├── 📄 BasicSphere.prefab
│       │   ├── 📄 BasicCapsule.prefab
│       │   ├── 📄 SimpleTree.prefab
│       │   └── 📄 SimpleHouse.prefab
│       └── 📁 Materials/
│           ├── 📄 DefaultMaterial.mat  # Basic materials (NEW)
│           ├── 📄 TreeMaterial.mat
│           └── 📄 HouseMaterial.mat
│
└── 📁 Editor Default Resources/      # Editor resources (NEW)
    ├── 📄 OllamaAI_Icon.png          # Package icon
    └── 📁 UI/
        └── 📄 OllamaAI_WindowStyle.uss # UI styles
