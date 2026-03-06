using System;
using UnityEngine;

namespace Template.OldDataCapture
{
    public class OldScoreManager: MonoBehaviour
    {
        public static Action<float> onScoreUpdated;

        public void AddScore(float score)
        {
            DataCaptureManager.instance.GetCurrentPlayer.Score += score;
            onScoreUpdated?.Invoke(DataCaptureManager.instance.GetCurrentPlayer.Score);
        }
        
        public void UpdateScore(float score)
        {
            DataCaptureManager.instance.GetCurrentPlayer.Score = score;
            onScoreUpdated?.Invoke(DataCaptureManager.instance.GetCurrentPlayer.Score);
        }

        public void UploadScore()
        {
            _ = DataCaptureManager.instance.SendScoreToDB();
        }
    }
}