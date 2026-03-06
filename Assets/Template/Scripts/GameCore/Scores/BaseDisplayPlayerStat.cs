using Nimlok.DataCapture;
using TMPro;
using UnityEngine;

namespace GameCore.Scores
{
    public class BaseDisplayPlayerStat: MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI textMeshProUGUI;
        [SerializeField] private string defaultString;

        private PlayerData player;
        
        protected void AssignPlayer(PlayerData playerData)
        {
            player = playerData;
        }
        
        protected void UpdateStatsText(PlayerData player, float score)
        {
            if (player != this.player)
                return;
            
            textMeshProUGUI.text = score.ToString("00");
        }

        protected void Reset()
        {
            textMeshProUGUI.text = defaultString;
        }
    }
}