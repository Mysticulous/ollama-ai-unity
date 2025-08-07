using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using OllamaAI.Unity.Editor;

namespace OllamaAI.Unity.Tests.Editor
{
    public class EditorTests
    {
        [Test]
        public void OllamaAIWindow_CanBeOpened()
        {
            // Test that the window can be opened without errors
            var window = EditorWindow.GetWindow<OllamaAIWindow>();
            Assert.IsNotNull(window);
            window.Close();
        }

        [Test]
        public void AssetManager_GetInstance_ReturnsValidInstance()
        {
            var instance = AssetManager.GetInstance();
            Assert.IsNotNull(instance);
        }

        [Test]
        public void ProjectManager_GetInstance_ReturnsValidInstance()
        {
            var instance = ProjectManager.GetInstance();
            Assert.IsNotNull(instance);
        }
    }
}
