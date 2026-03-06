using System;
using System.Collections.Generic;
using LeaderBoard;
using Newtonsoft.Json;
using Nimlok.DataCapture;
using Nimlok.WebRequests;
using UnityEngine;

namespace GameCore.Scores
{
    public class GameScoreManager : MonoBehaviour
    {
        [SerializeField] private int MinStreakScore;

        private List<ScoreData> scoresData = new List<ScoreData>();
        public Action<PlayerData, float> onScoreChange;
        public Action<PlayerData, float> onMultiplierChange;
        
        #region Singleton
        public static GameScoreManager instance;
        
        private const string webrequestURL = "https://nimlok.services/DataCapture/scores.php";
        
        private void CreateSingleton()
        {
            instance ??= this;
            if (instance != this) { Destroy(this); }
        }
        #endregion

        #region Unity Events
        private void OnDisable()
        {
            onScoreChange = null;
            onMultiplierChange = null; 
        }

        private void Awake()
        {
            CreateSingleton();
        }
        #endregion
    
        public void ResetScore()
        {
            scoresData.Clear();
        }
    
        public void AddScore(float score, PlayerData player)
        {
            var playerScore = FindPlayer(player);
            playerScore.Score += score;
            onScoreChange?.Invoke(player, playerScore.Score);
        }
    
        public void UpdateScore(float score, PlayerData player)
        {
            var playerScore = FindPlayer(player);
            playerScore.Score = score;
            onScoreChange?.Invoke(player, score);
        }
    
        public void AddToStreak(float streak, PlayerData player)
        {
            var playerScore = scoresData.Find(x => x.UserID == player.UserID) 
                              ?? AddPlayer(new PlayerData(), 0);

            var additionalData = playerScore.GetAdditionalData<Dictionary<string, float>>();
            if (additionalData == null)
            {
                additionalData = new Dictionary<string, float> { { "Streak", streak } };
                playerScore.AddAdditionalData(additionalData);
                return;
            }
            
            additionalData["Streak"] += streak;
            playerScore.AddAdditionalData(additionalData);
            onMultiplierChange?.Invoke(player, additionalData["Streak"]);
        }

        public void UpdateStreak(float streak, PlayerData player)
        { 
            var playerScore = scoresData.Find(x => x.UserID == player.UserID);
            playerScore.AddAdditionalData(new Dictionary<string, float>()
            {
                ["Streak"] = streak,
            });
            onMultiplierChange?.Invoke(player, streak);
        }
        
        public float GetScore(PlayerData playerData)
        {
            var playerScore = scoresData.Find(x => x.UserID == playerData.UserID) ?? AddPlayer(new PlayerData(), 0);
            return playerScore.Score;
        }
    
        private ScoreData FindPlayer(PlayerData player)
        {
            return scoresData.Find(x => x.UserID == player.UserID) ?? AddPlayer(player, 0);
        }
    
        private ScoreData AddPlayer(PlayerData playerData, float score)
        {
            var newScore = new ScoreData()
            {
                UserID = playerData.UserID,
                Score = score,
                Username = $"{playerData.FirstName} {playerData.LastName}"
            };
            
            newScore.AddAdditionalData(new Dictionary<string, object> { { "FirstName", playerData.FirstName }, {"LastName", playerData.LastName } });
            scoresData.Add(newScore);
            return newScore;
        }

        public void UploadScore()
        {
            if (scoresData.Count <= 0)
                return;
        
            SendScoreData(scoresData);
        }

   
        private void SendScoreData(List<ScoreData> scoreData)
        {
            string scoreJson;
            try
            {
                scoreJson = JsonConvert.SerializeObject(scoreData);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to json Score: {e}");
                return;
            }
            
            WebRequestManager.instance.AddRequest(new WebRequest(
                RequestType.POST,
                webrequestURL,
                _headers: new Dictionary<string, string>
                {
                    { "source", "unity" },
                    { "purpose", "add" }
                },
                _body: scoreJson,
                _success: (response) => { Debug.Log($"Response: {response}"); },
                _failure: (string response, int count) => { Debug.Log($"[Attempt {count}]: {response}"); }
            ));
        }
    }
}