using UnityEngine;
using UnityEngine.Events;

namespace GameCore
{
    public class GameEvents : MonoBehaviour
    {
        public UnityEvent OnGameStarted;
        public UnityEvent OnGamePaused;
        public UnityEvent OnGameResumed;
        public UnityEvent OnGameEnded;

        [SerializeField] private bool startGameOnEnable = false;
    
        private bool gameActive;
    
        public bool GameActive => gameActive;
        
        public static GameEvents Instance { get; private set; }

        private void OnEnable()
        {
            if (startGameOnEnable) StartGame();
        }
        
        private void Start()
        {
            CreateSingleton();
        }

        private void CreateSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        public void StartGame()
        {
            gameActive = true;
            OnGameStarted?.Invoke();
        }

        public void PauseGame()
        {
            gameActive = false;
            OnGamePaused?.Invoke();
        }

        public void ResumeGame()
        {
            gameActive = true;
            OnGameResumed?.Invoke();
        }

        public void EndGame()
        {
            gameActive = false;
            OnGameEnded?.Invoke();
        }
    }
}

