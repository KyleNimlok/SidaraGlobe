

using Nimlok.DataCapture;

namespace GameCore.Scores
{
    public class SinglePlayerDisplayMultiplier : BaseDisplayMultiplier
    {
        protected override void OnEnable()
        {
            if (PlayerManager.instance == null || PlayerManager.instance.CurrentPlayers.Count <= 0)
                return;
            
            AssignPlayer(PlayerManager.instance.CurrentPlayers[0]);
      
            base.OnEnable();
        }
    }
}

