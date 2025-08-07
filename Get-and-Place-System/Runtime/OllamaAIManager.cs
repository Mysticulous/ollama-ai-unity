using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;


namespace OllamaAI.Unity
{
    [System.Serializable]
    public class OllamaRequest
    {
        public string model;
        public string prompt;
        public bool stream = false;
    }


    [System.Serializable]
    public class OllamaResponse
    {
        public string response;
        public bool done;
        public string model;
    }


    public class OllamaAIManager : MonoBehaviour
    {
        [Header("Ollama Configuration")]
        public string ollamaUrl = "http://localhost:11434";
        public string defaultModel = "llama3.2";
        
        public static OllamaAIManager Instance { get; private set; }
        
        public event System.Action<string> OnResponseReceived;
        public event System.Action<string> OnError;


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }


        public void SendPrompt(string prompt, System.Action<string> callback = null)
        {
            StartCoroutine(SendPromptCoroutine(prompt, callback));
        }


        private IEnumerator SendPromptCoroutine(string prompt, System.Action<string> callback)
        {
            var request = new OllamaRequest
            {
                model = defaultModel,
                prompt = prompt,
                stream = false
            };


            string jsonData = JsonConvert.SerializeObject(request);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);


            using (UnityWebRequest webRequest = new UnityWebRequest($"{ollamaUrl}/api/generate", "POST"))
            {
                webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
                webRequest.downloadHandler = new DownloadHandlerBuffer();
                webRequest.SetRequestHeader("Content-Type", "application/json");


                yield return webRequest.SendWebRequest();


                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var response = JsonConvert.DeserializeObject<OllamaResponse>(webRequest.downloadHandler.text);
                        OnResponseReceived?.Invoke(response.response);
                        callback?.Invoke(response.response);
                    }
                    catch (Exception e)
                    {
                        string error = $"JSON Parse Error: {e.Message}";
                        OnError?.Invoke(error);
                        callback?.Invoke(error);
                    }
                }
                else
                {
                    string error = $"Network Error: {webRequest.error}";
                    OnError?.Invoke(error);
                    callback?.Invoke(error);
                }
            }
        }
    }
}