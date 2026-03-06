using GameCore.Scores;

namespace Template.OldDataCapture
{
    public class OldDataScoreAnimation: AnimateFinalScore
    {
        protected override void OnEnable()
        {
            base.OnEnable();
            var player = DataCaptureManager.instance.GetCurrentPlayer;
            if (player == null)
                return;
            
            AssignTargetScore(player.Score);
        }
    }
}