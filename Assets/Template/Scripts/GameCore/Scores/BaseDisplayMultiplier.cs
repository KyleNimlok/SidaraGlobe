namespace GameCore.Scores
{
    public class BaseDisplayMultiplier:BaseDisplayPlayerStat
    {
        protected virtual void OnEnable()
        {
            if(GameScoreManager.instance != null)
                GameScoreManager.instance.onMultiplierChange += UpdateStatsText;
        }

        private void OnDisable()
        {
            if(GameScoreManager.instance != null)
                GameScoreManager.instance.onMultiplierChange += UpdateStatsText;
            Reset();
        }
    }
}