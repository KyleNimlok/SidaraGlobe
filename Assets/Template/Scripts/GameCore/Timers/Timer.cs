using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace GameCore.Timers
{
    public class Timer: MonoBehaviour
    {
        [SerializeField] private bool autoStart;
        [SerializeField, HideIf("infiniteCount")] protected int maxTime = 10;
        [SerializeField] private bool infiniteCount;
        
        [ShowInInspector, ReadOnly] protected float currentTime;
        private bool active;
        
        [Space]
        public UnityEvent<float> OnValueChanged;
        public UnityEvent onCountDownComplete;
        public UnityEvent<float> onCountDownPaused;
        public UnityEvent onCountDownStopped;

        public int GetMaxTime => maxTime;

        public float GetCurrentTime => currentTime;
        
        public int GetMinutes =>TimeSpan.FromSeconds(currentTime).Minutes;
        public float GetSeconds => TimeSpan.FromSeconds(currentTime).Seconds;
        
        #region Unity Functions
        private void Awake()
        {
            ResetTimer();
        }

        private void OnEnable()
        {
            if(autoStart)
                StartTimer();
        }

        #endregion

        public void StartTimer()
        {
            active = true;
        }

        public void Pause()
        {
            active = false;
            onCountDownPaused?.Invoke(currentTime);
        }

        public void Stop()
        {
            ResetTimer();
            onCountDownStopped?.Invoke();
        }

        public void UpdateCountDownTime(int newTime)
        {
            maxTime = newTime;
        }
        
        private void Update()
        {
            if (!active)
                return;
            
            AdjustTime();
            
            if (infiniteCount)
                return;
            
            if (!EndCount()) 
                return;
            
            ResetTimer();
            onCountDownComplete?.Invoke();
        }

        protected virtual void AdjustTime()
        {
            OnValueChanged?.Invoke(currentTime);
        }

        protected virtual bool EndCount()
        {
            return false;
        }
        
        public virtual void ResetTimer()
        {
            active = false;
            OnValueChanged?.Invoke(currentTime);
        }
    }
}