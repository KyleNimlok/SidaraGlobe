using Nimlok.DataCapture;
using UnityEngine;

namespace GameCore.Scores
{
    public class SinglePlayerAddScore : MonoBehaviour
    {
        public void AddScore(float value)
        {
            if (PlayerManager.instance == null || PlayerManager.instance.CurrentPlayers.Count <= 0)
                return;
        
            GameScoreManager.instance.AddScore(value, PlayerManager.instance.CurrentPlayers[0]);
        }

        public void UpdateScore(float value)
        {
            if (PlayerManager.instance == null || PlayerManager.instance.CurrentPlayers.Count <= 0)
                return;
        
            GameScoreManager.instance.UpdateScore(value, PlayerManager.instance.CurrentPlayers[0]);
        }

        public void AddStreak(float value)
        {
            if (PlayerManager.instance == null || PlayerManager.instance.CurrentPlayers.Count <= 0)
                return;
            GameScoreManager.instance.AddToStreak(value, PlayerManager.instance.CurrentPlayers[0]);
        }
    }
}

