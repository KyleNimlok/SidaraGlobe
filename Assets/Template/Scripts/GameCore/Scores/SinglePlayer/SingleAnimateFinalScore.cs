using Nimlok.DataCapture;

namespace GameCore.Scores
{
    public class SingleAnimateFinalScore: AnimateFinalScore
    {
        protected override void OnEnable()
        {
            base.OnEnable();
            if (PlayerManager.instance == null || PlayerManager.instance.CurrentPlayers.Count <= 0)
                return;
            
            AssignTargetScore(GameScoreManager.instance.GetScore(PlayerManager.instance.CurrentPlayers[0]));
        }
    }
}