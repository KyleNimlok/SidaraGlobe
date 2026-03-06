using Udar.SceneManager;
using UnityEngine;

namespace Template.Scenes
{
    public class TransitionSceneComponent : MonoBehaviour
    {
        [SerializeField] private SceneField m_SceneName;
        [SerializeField] private bool loadingScene;

        public void TransitionToScene()
        {
            if (m_SceneName == null)
            {
                Debug.Log($"Scene not set in component {name}");
                return;
            }
      
            SceneManager.TransitionToScene?.Invoke(m_SceneName, loadingScene);
        }
    }

}
