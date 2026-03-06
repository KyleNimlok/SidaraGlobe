using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Template.OldDataCapture
{
    public static class WebRequests
    {
        public static async Task<UnityWebRequest> Post(string url, WWWForm form)
        {
            UnityWebRequest www = UnityWebRequest.PostWwwForm(url, form.ToString());
            await www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success) 
                return www;
            
            Debug.LogError(www.error);
            www.Dispose();
            return www;
        }
    }
}