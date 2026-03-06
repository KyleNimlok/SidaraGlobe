using UnityEngine;

namespace GameCore.Timers
{
    public class CountDownTimer: Timer
    {
        protected override void AdjustTime()
        {
            currentTime -= Time.deltaTime;
            base.AdjustTime();
        }

        protected override bool EndCount()
        {
            return currentTime <= 0;
        }

        public override void ResetTimer()
        {
            currentTime = maxTime;
            base.ResetTimer();
        }
    }
}