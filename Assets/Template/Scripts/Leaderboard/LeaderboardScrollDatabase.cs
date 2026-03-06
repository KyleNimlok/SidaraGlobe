using Nimlok.DataCapture;
using Nimlok.LeaderBoard;
using UnityEngine;

namespace Template.Scripts.Leaderboard
{
    [RequireComponent(typeof(LeaderboardAutoScroll))]
    public class LeaderboardScrollDatabase: MonoBehaviour
    {
        private LeaderboardAutoScroll leaderboardAutoScroll;
        
        public void ScrollToCurrentPlayer()
        {
            if (PlayerManager.instance.CurrentPlayers == null || PlayerManager.instance.CurrentPlayers.Count <= 0)
                return;
            
            if (leaderboardAutoScroll == null)
            {
                leaderboardAutoScroll = GetComponent<LeaderboardAutoScroll>();
            }
            
            leaderboardAutoScroll.ScrollToPlayer(PlayerManager.instance.CurrentPlayers[0].UserID);
        }
    }
}