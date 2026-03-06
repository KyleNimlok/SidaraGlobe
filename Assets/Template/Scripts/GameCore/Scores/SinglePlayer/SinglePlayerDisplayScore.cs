

using Nimlok.DataCapture;

namespace GameCore.Scores
{
    public class SinglePlayerDisplayScore: BaseDisplayScore
    {
        protected override void OnEnable()
        {
            base.OnEnable();
            if (PlayerManager.instance == null || PlayerManager.instance.CurrentPlayers.Count <= 0)
                return;
            
            AssignPlayer(PlayerManager.instance.CurrentPlayers[0]);
        }
    }
}