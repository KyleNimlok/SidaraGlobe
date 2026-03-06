using Udar.SceneManager;
using UnityEngine;

namespace Template.Scenes
{
    public class LoadSceneComponent : MonoBehaviour
    {
        [SerializeField] private SceneField m_SceneName;

        public void LoadScene()
        {
            if (m_SceneName == null)
            {
                Debug.Log($"Scene not set in component {name}");
                return;
            }
      
            SceneManager.AddScene?.Invoke(m_SceneName);
        }
    }
}
