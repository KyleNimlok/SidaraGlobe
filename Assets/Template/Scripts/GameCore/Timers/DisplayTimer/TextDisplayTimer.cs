using TMPro;
using UnityEngine;

namespace GameCore.Timers
{
    public class TextDisplayTimer : MonoBehaviour
    {
        [SerializeField] private Timer timer;
        [SerializeField] private TextMeshProUGUI textMesh;
        [SerializeField] private TimeDisplay _timeDisplay;

        private void OnEnable()
        {
            if(timer == null)
                return;
        
            timer.OnValueChanged.AddListener(UpdateText);
            UpdateText(timer.GetCurrentTime);
        }

        private void OnDisable()
        {
            if(timer != null)
                timer.OnValueChanged.RemoveListener(UpdateText);
        }

        private void UpdateText(float currentTime)
        {
            textMesh.text = _timeDisplay.GetTime(currentTime);
        }
    }

}
