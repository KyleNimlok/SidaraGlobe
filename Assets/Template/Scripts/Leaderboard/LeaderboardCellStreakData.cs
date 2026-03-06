using System.Collections.Generic;
using System.Globalization;
using LeaderBoard;
using Nimlok.LeaderBoard;

public class LeaderboardCellStreakData : LeaderboardCellAdditionalData 
{
    protected override void PopulateData(ScoreData leaderBoardData)
    {
        var additionalData = leaderBoardData.GetAdditionalData<Dictionary<string, float>>();
        if (additionalData == null || !additionalData.ContainsKey("Streak"))
            return;

        title.text = additionalData["Streak"].ToString(CultureInfo.InvariantCulture);
    }
}
