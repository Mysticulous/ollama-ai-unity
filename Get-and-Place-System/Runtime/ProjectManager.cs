using System.Collections.Generic;
using UnityEngine;
using System.IO;


namespace OllamaAI.Unity
{
    [System.Serializable]
    public class ProjectData
    {
        public string projectName;
        public string description;
        public List<string> assetPaths = new List<string>();
        public List<string> tags = new List<string>();
        public string createdDate;
    }


    public class ProjectManager : ScriptableObject
    {
        [SerializeField]
        private List<ProjectData> projects = new List<ProjectData>();
        
        public List<ProjectData> Projects => projects;


        public void CreateProject(string name, string description)
        {
            var project = new ProjectData
            {
                projectName = name,
                description = description,
                createdDate = System.DateTime.Now.ToString()
            };
            
            projects.Add(project);
            SaveData();
        }


        public void AddAssetToProject(string projectName, string assetPath)
        {
            var project = projects.Find(p => p.projectName == projectName);
            if (project != null && !project.assetPaths.Contains(assetPath))
            {
                project.assetPaths.Add(assetPath);
                SaveData();
            }
        }


        public void RemoveProject(string projectName)
        {
            projects.RemoveAll(p => p.projectName == projectName);
            SaveData();
        }


        private void SaveData()
        {
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();
        }


        public static ProjectManager GetInstance()
        {
            string path = "Assets/OllamaAI/Data/ProjectManager.asset";
            var instance = UnityEditor.AssetDatabase.LoadAssetAtPath<ProjectManager>(path);
            
            if (instance == null)
            {
                instance = CreateInstance<ProjectManager>();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                UnityEditor.AssetDatabase.CreateAsset(instance, path);
                UnityEditor.AssetDatabase.SaveAssets();
            }
            
            return instance;
        }
    }
}