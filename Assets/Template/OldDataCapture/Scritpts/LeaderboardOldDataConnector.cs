using System;
using System.Linq;
using LeaderBoard;
using Nimlok.LeaderBoard;
using UnityEngine;

namespace Template.OldDataCapture
{
    public class LeaderboardOldDataConnector: MonoBehaviour
    {
        [SerializeField] private LeaderboardDisplayManager leaderboardDisplayManager;
        [SerializeField] private bool isAscending;

        public async void RefreshLeaderboard()
        {
            try
            {
                var leaderboardData = await DataCaptureManager.instance.GetLeaderboard(isAscending);
                if(leaderboardData == null || leaderboardData.Count == 0)
                    return;

                var updatedScores = leaderboardData.Select(playerData => 
                    new ScoreData() { UserID = playerData.ID, Score = playerData.Score, 
                        Username = playerData.FirstName + " " + playerData.LastName}).ToList();

                leaderboardDisplayManager.PopulateLeaderboardControllers(updatedScores);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}