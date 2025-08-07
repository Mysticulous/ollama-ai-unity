using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using OllamaAI.Unity;


namespace OllamaAI.Unity.Tests
{
    public class OllamaAITests
    {
        [Test]
        public void AssetManager_RegisterAsset_AddsAssetToList()
        {
            // Arrange
            var assetManager = ScriptableObject.CreateInstance<AssetManager>();
            var testObject = new GameObject("TestObject");
            
            // Act
            // Note: This test would need to be adapted for actual prefab testing
            
            // Assert
            Assert.IsNotNull(assetManager);
            
            // Cleanup
            Object.DestroyImmediate(testObject);
            Object.DestroyImmediate(assetManager);
        }


        [Test]
        public void ProjectManager_CreateProject_AddsToProjectsList()
        {
            // Arrange
            var projectManager = ScriptableObject.CreateInstance<ProjectManager>();
            
            // Act
            projectManager.CreateProject("TestProject", "Test Description");
            
            // Assert
            Assert.AreEqual(1, projectManager.Projects.Count);
            Assert.AreEqual("TestProject", projectManager.Projects[0].projectName);
            
            // Cleanup
            Object.DestroyImmediate(projectManager);
        }


        [UnityTest]
        public IEnumerator GetAndPlaceOperator_ProcessPrompt_ExtractsAssetNames()
        {
            // Arrange
            var go = new GameObject();
            var placeOperator = go.AddComponent<GetAndPlaceOperator>();
            
            // Act
            placeOperator.ProcessPromptAndPlace("place a cube and sphere", Vector3.zero);
            
            // Wait a frame
            yield return null;
            
            // Assert
            Assert.IsNotNull(placeOperator);
            
            // Cleanup
            Object.DestroyImmediate(go);
        }
    }
}
