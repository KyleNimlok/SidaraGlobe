using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Nimlok.DataCapture.Input;
using UnityEngine;
using UnityEngine.Networking;

namespace Template.OldDataCapture
{
    public class DataCaptureManager: MonoBehaviour
    {
        [Header("Client Login Details")]
        [SerializeField] private string username = "Template";
        [SerializeField] private string password = "";
        [SerializeField] private string GameName;
        
        private const string url = "https://nimlokdata.co.uk/DataCapture/functionsV2.php";
        private const string salt = "8BEsynfes3drgZTQ";

        private PlayerData currentPlayer;
        
        public PlayerData GetCurrentPlayer => currentPlayer;
        
        #region Singleton
        public static DataCaptureManager instance { get; private set; }
        private void CreateSingleton()
        {
            instance ??= this;
            if (instance != this) { Destroy(this); }
        }
        #endregion

        private void Start()
        {
            CreateSingleton();
        }

        private void Awake()
        {
            if(string.IsNullOrEmpty(GameName))
                GameName = Application.productName;
        }
        
        public async Task<UnityWebRequest.Result> GetPlayerFromPinCode(string pinCode) // get player data from 8 digit User Pin
        {
            WWWForm form = new WWWForm(); 
            form = GetUsernamePassword(form);
            form.AddField("CheckUserID", "true");
            form.AddField("UserID", pinCode);
            var result =  await GetPlayerData(form);
            if (result != UnityWebRequest.Result.Success)
                return result;
            
            currentPlayer.UserID = pinCode;
            return result;
        }
        
        public async Task<UnityWebRequest.Result> GetDataForCard(string CardID)
        {
            WWWForm form = new WWWForm(); 
            form = GetUsernamePassword(form);
            form.AddField("RequestUser", "true");
            form.AddField("CardID", CardID);
            var result = await GetPlayerData(form);
            if(result != UnityWebRequest.Result.Success)
                return result;
            
            currentPlayer.CardID = CardID;
            return result;
        }

        public async Task<UnityWebRequest.Result> SendUserData(PlayerData player, List<DataInput> playerData) // Submit new/existing user to the database
        {
            WWWForm form = new WWWForm(); 
            form = GetUsernamePassword(form);
            form.AddField("NewUser", "true");
            
            foreach (var field in playerData)
            {
                if(string.IsNullOrEmpty(field.GetValue()))
                    continue;
                
                form.AddField(field.FieldName(), field.GetValue());
            }
            
            UnityWebRequest webRequest = UnityWebRequest.Post(url, form);
            await webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(webRequest.error);
                return webRequest.result;
            }
            
            if (!CheckFailedRequest(webRequest.downloadHandler.text))
                return UnityWebRequest.Result.DataProcessingError;
            
            player.UserID = GetDataInString("UserID", webRequest.downloadHandler.text);
            currentPlayer = player;
            return webRequest.result;
        }

        public async Task<UnityWebRequest.Result> SendScoreToDB() // Add this score to DB for current player
        {
            WWWForm form = new WWWForm(); form = GetUsernamePassword(form);
            form.AddField("AddScore", "true");
            form.AddField("Game", GameName);
            form.AddField("Score", currentPlayer.Score.ToString());
            if (currentPlayer.UserID != null) form.AddField("UserID", currentPlayer.UserID.Replace("\r", "").Replace("\n", ""));
            if (currentPlayer.CardID != null) form.AddField("CardID", currentPlayer.CardID.Replace("\r", "").Replace("\n", ""));
            
            UnityWebRequest webrequest = UnityWebRequest.Post(url, form);
            await webrequest.SendWebRequest();

            if (webrequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(webrequest.error);
                return webrequest.result;
            }
            
            webrequest.Dispose();
            return webrequest.result;
        }
        
        public async Task<UnityWebRequest.Result> SendUpdatedUserData(string fieldToUpdate, string valueToUpdate) // Submit current user to the database for update
        {
            WWWForm form = new WWWForm(); form = GetUsernamePassword(form);
            form.AddField("UpdateUser", "true");
            string UserID = currentPlayer.UserID.Replace("\r", "").Replace("\n","");
            if (UserID != string.Empty) form.AddField("UserID", UserID);
            form.AddField(fieldToUpdate, valueToUpdate);
            
            UnityWebRequest webRequest = UnityWebRequest.Post(url, form);
            await webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(webRequest.error);
                return webRequest.result;
            }
            
            webRequest.Dispose();
            return webRequest.result;
        }

        public async Task<List<PlayerData>> GetLeaderboard(bool ASC)
        {
            WWWForm form = new WWWForm(); 
            form = GetUsernamePassword(form); // required for all web interactions
            form.AddField("PrintScores", "true");
            form.AddField("Game", GameName);
            if (ASC) form.AddField("OrderASC", ASC.ToString());
        
            UnityWebRequest webRequest = UnityWebRequest.Post(url, form);
            await webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(webRequest.error);
                webRequest.Dispose();
                return null;
            }

            if (!CheckFailedRequest(webRequest.downloadHandler.text))
                return null;
            
            var players = new List<PlayerData>();
            string[] stringSeparators = new string[] { "<br>" };
            string[] results = webRequest.downloadHandler.text.Split(stringSeparators, StringSplitOptions.RemoveEmptyEntries);
            foreach (var result in results)
            {
                var player = ProcessPlayerData(result);
                if(player == null) 
                    continue;
                
                players.Add(player);
            }
            
            webRequest.Dispose();
            return players;
        }
        
        private async Task<UnityWebRequest.Result> GetPlayerData(WWWForm form)
        {
            UnityWebRequest webrequest = UnityWebRequest.Post(url, form);
            await webrequest.SendWebRequest();
        
            if (webrequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(webrequest.error);
                webrequest.Dispose();
                return webrequest.result;
            }

            if (!CheckFailedRequest(webrequest.downloadHandler.text))
                return UnityWebRequest.Result.ConnectionError;
            
            var player = ProcessPlayerData(webrequest.downloadHandler.text);
            if (player == null)
                return UnityWebRequest.Result.DataProcessingError;
            
            currentPlayer = player;
            return UnityWebRequest.Result.Success;
        }
        
        private PlayerData ProcessPlayerData(string data, List<DataInput> additionalFields = null)
        {
            PlayerData newPLAYER = new PlayerData();
            newPLAYER.UserID = GetDataInString("UserID", data);
            int.TryParse(GetDataInString("ID", data), out newPLAYER.ID);
            if (string.IsNullOrEmpty(newPLAYER.UserID) && newPLAYER.ID == 0)
                return null;
            
            newPLAYER.CardID = GetDataInString("CardID", data);
            newPLAYER.FirstName = GetDataInString("FirstName", data);
            newPLAYER.LastName = GetDataInString("LastName", data);
            float.TryParse(GetDataInString("Score", data), out newPLAYER.Score);
            if (additionalFields != null)
            {
                foreach (var field in additionalFields)
                {
                    newPLAYER.additionalData.Add(GetDataInString(field.FieldName(), data));
                }
            }
            
            return newPLAYER;
        }
        
        private WWWForm GetUsernamePassword(WWWForm form) // hashes password and sets up form to include username, hashed password and FromUnity
        {
            string finalPassword = password + salt;
            string hashedPassword = sha256Hash(finalPassword) + DateTime.UtcNow.ToString("dd-MM-yyyy");
            form.AddField("username", username);
            form.AddField("password", sha256Hash(hashedPassword));
            form.AddField("FromUnity", "true");
            return form;
        }
        
        private string sha256Hash(string dataToHash)
        {
            using SHA256Managed sha256 = new SHA256Managed();
            byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(dataToHash));
            return hash.Aggregate("", (current, b) => current + b.ToString("x2"));
        }
        
        private string GetDataInString(string contentToPull, string source)
        {
            return !source.Contains(contentToPull) ? string.Empty : 
                GetStringContent(source, contentToPull + "=");
        }
        
        private string GetStringContent(string content, string findAfter)
        {
            int pFrom = content.IndexOf(findAfter, StringComparison.Ordinal) + findAfter.Length-1;
            int pTo = content.Substring(pFrom, content.Length - pFrom).IndexOf(";", StringComparison.Ordinal);
            if (pTo <= 0)
            {
                pTo = content.Length - pFrom;
            }
            
            return content.Substring(pFrom, pTo).Replace("=","");
        }
        
        private bool CheckFailedRequest(string result)
        {
            if (result.ToLower().Contains("error"))
            {
                Debug.LogWarning(result);
                return false;
            }

            if (result.ToLower().Contains("User not found"))
            {
                Debug.LogWarning(result);
                return false;
            }
            
            if (result.ToLower().Contains("incorrect password"))
            {
                Debug.LogWarning("Login failed - incorrect password");
                return false;
            }
            
            if (result.ToLower().Contains("incorrect username"))
            {
                Debug.LogWarning("Login failed - incorrect username");
                return false;
            }
            
            if (result.ToLower().Contains("password accepted"))
            {
                Debug.Log("Login success");
                return true;
            }
            
            if (result.ToLower().Contains("Success"))
            {
                Debug.Log("Login success");
                return true;
            }
            
            Debug.LogError($"Failed Request: {result}");
            return false;
        }
    }
}