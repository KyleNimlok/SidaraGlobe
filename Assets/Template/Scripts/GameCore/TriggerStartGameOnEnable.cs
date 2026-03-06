using UnityEngine;

namespace GameCore
{
    public class TriggerStartGameOnEnable : MonoBehaviour
    {
        void OnEnable()
        {
            GameEvents.Instance.StartGame();
        }
    }
}


