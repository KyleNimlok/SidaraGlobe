using UnityEngine;

namespace GameCore.Timers
{
    public class CountUpTimer: Timer
    {
        protected override void AdjustTime()
        {
            currentTime += Time.deltaTime;
            base.AdjustTime();
        }

        protected override bool EndCount()
        {
            return currentTime >= maxTime;
        }

        public override void ResetTimer()
        {
            currentTime = 0;
            base.ResetTimer();
        }
    }
}