using Nimlok.DataCapture;
using Nimlok.LeaderBoard;
using UnityEngine;

[RequireComponent(typeof(LeaderboardHighlightUser))]
public class LeaderboardHighlightDataBaseConnector : MonoBehaviour
{
    private LeaderboardHighlightUser leaderboardHighlightUser;
    
    private void Awake()
    {
        leaderboardHighlightUser = GetComponent<LeaderboardHighlightUser>();
    }

    public void HighlightAllPlayers()
    {
        if (PlayerManager.instance.CurrentPlayers == null || PlayerManager.instance.CurrentPlayers.Count == 0)
                    return;
        
        var players = PlayerManager.instance.CurrentPlayers;
        var playerID = players.ConvertAll(x => x.UserID);
        leaderboardHighlightUser.HighlightMultipleUsersViaUserID(playerID);
    }

    public void HighlightCurrentPlayer()
    {
        if (PlayerManager.instance.CurrentPlayers == null || PlayerManager.instance.CurrentPlayers.Count == 0)
            return;
        
        leaderboardHighlightUser.HighLightSingleUserViaUserID(PlayerManager.instance.CurrentPlayers[0].UserID);
    }
}
