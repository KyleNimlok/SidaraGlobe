using System;
using TMPro;
using UnityEngine;

namespace GameCore.Scores
{
    public class AnimateFinalScore : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI textMeshProUGUI;
    
        [Tooltip("The length of time the animation will take")] [SerializeField] private float animateTime = 2f;
        [SerializeField] private bool playOnEnable;
    
        private bool active;
        private float lerp;
        private float targetScore;
        private float displayedScore;
        
        protected virtual void OnEnable()
        {
            displayedScore = 0f;
            lerp = 0f;
            active = playOnEnable;
        }
    
        private void OnDisable()
        {
            Reset();
        }
    
        void Update()
        {
            if (!active)
                return;
            
            AnimateScore();
        }
    
        public void TriggerAnimation()
        {
            active = true;
        }
    
        public void AssignTargetScore(float score)
        {
            targetScore = score;
        }
        
        private void AnimateScore()
        {
            lerp += Time.deltaTime;
            var percentageComplete = lerp / animateTime;
            displayedScore = Mathf.Lerp(0f, targetScore, percentageComplete);
            textMeshProUGUI.text = displayedScore.ToString("n0");
    
            if (percentageComplete >= 1)
            {
                Reset();
            }
        }
    
        private void Reset()
        {
            active = false;
            displayedScore = 0f;
            lerp = 0f;
        }
    }
}

