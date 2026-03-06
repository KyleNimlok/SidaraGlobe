using Udar.SceneManager;
using UnityEngine;

namespace Template.Scenes
{
    public class UnloadSceneComponent: MonoBehaviour
    {
        [SerializeField] private SceneField m_SceneName;

        public void UnloadScene()
        {
            if (m_SceneName == null)
            {
                Debug.Log($"Scene not set in component {name}");
                return;
            }
      
            SceneManager.UnloadSpecificScene?.Invoke(m_SceneName);
        }
    }
}