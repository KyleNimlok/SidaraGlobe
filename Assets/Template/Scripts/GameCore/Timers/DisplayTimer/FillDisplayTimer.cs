using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Timers
{
    public class FillDisplayTimer: MonoBehaviour
    {
        [SerializeField] private Timer timer;
        [SerializeField] private Image fillImage;

        private void OnEnable()
        {
            if (timer == null) 
                return;
            
            timer.OnValueChanged.AddListener(UpdateDisplay);
            UpdateDisplay(timer.GetCurrentTime);
        }

        private void OnDisable()
        {
            if (timer != null)
                timer.OnValueChanged.RemoveListener(UpdateDisplay);
        }

        private void UpdateDisplay(float currentTime)
        {
            var percentage = currentTime / timer.GetMaxTime;
            fillImage.fillAmount = percentage;
        }
    }
}