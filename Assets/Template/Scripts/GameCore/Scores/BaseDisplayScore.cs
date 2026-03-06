namespace GameCore.Scores
{
    public class BaseDisplayScore: BaseDisplayPlayerStat
    {
        protected virtual void OnEnable()
        {
            if(GameScoreManager.instance != null) 
                GameScoreManager.instance.onScoreChange += UpdateStatsText;
        }

        private void OnDisable()
        {
            if(GameScoreManager.instance != null) 
                GameScoreManager.instance.onScoreChange -= UpdateStatsText;
            Reset();
        }
    }
}