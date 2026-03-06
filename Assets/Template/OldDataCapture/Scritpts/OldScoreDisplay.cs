using Template.OldDataCapture;
using TMPro;
using UnityEngine;

public class OldScoreDisplay : MonoBehaviour
{
   [SerializeField] private TextMeshProUGUI scoreText;

   public void OnEnable()
   {
      OldScoreManager.onScoreUpdated += UpdateScoreText;
   }

   public void OnDisable()
   {
      OldScoreManager.onScoreUpdated -= UpdateScoreText;
   }

   private void UpdateScoreText(float score)
   {
      scoreText.text = score.ToString();
   }
}
