using System;
using System.Collections;
using Udar.SceneManager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Template.Scenes
{
    public class SceneManager : MonoBehaviour
{
    [SerializeField] private SceneField startingScene;
    [SerializeField] private SceneField loadingScene;
    
    private SceneField currentScene;
    private bool sceneLoading;

    public static Action<SceneField, bool> TransitionToScene;
    public static Action<SceneField> AddScene;
    public static Action<SceneField> UnloadSpecificScene;

    private void OnEnable()
    {
        AddScene += LoadScene;
        TransitionToScene += TransitionScene;
        UnloadSpecificScene += UnloadScene;
    }

    private void OnDisable()
    {
        AddScene -= LoadScene;
        TransitionToScene -= TransitionScene;
        UnloadSpecificScene -= UnloadScene;
    }

    private void Start()
    {
        if(startingScene != null)
            TransitionScene(startingScene, false);
    }

    public void LoadScene(SceneField sceneField)
    {
        if (sceneField == null || CheckSceneIsLoaded(sceneField))
            return;
        
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneField.Name, LoadSceneMode.Additive);
    }

    public void UnloadScene(SceneField sceneField)
    {
        if (sceneField == null || !CheckSceneIsLoaded(sceneField))
            return;
        
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneField.Name);
    }
    
    public void TransitionScene(SceneField sceneName, bool loadingSceneEnable)
    {
        if (sceneLoading)
            return;

        if (CheckSceneIsLoaded(sceneName))
            return;
        
        if (sceneName == null || string.IsNullOrEmpty(sceneName.Name))
        {
            Debug.LogError($"Scene Empty or not in build settings: {sceneName}");
            return;
        }
        
        StartCoroutine(LoadSceneCoroutine(sceneName, loadingSceneEnable));
    }
    
    private IEnumerator LoadSceneCoroutine(SceneField sceneName, bool loadingScene)
    {
        if(loadingScene) 
            LoadLoadingScene();
        
        sceneLoading = true;
        if(currentScene != null) UnloadScene(currentScene);
        var r = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName.Name, LoadSceneMode.Additive);
        //var r = Addressables.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        yield return new WaitUntil(() => r.isDone);
        currentScene = sceneName;
        sceneLoading = false;
        
        if(loadingScene) 
            UnloadLoadingScene();
    }
    
    private void LoadLoadingScene()
    {
        if (loadingScene == null)
        {
            Debug.LogWarning($"Missing loading scene {gameObject.name}");
            return;
        }
        
        //Addressables.LoadSceneAsync(LoadingScene, LoadSceneMode.Additive);
        UnityEngine.SceneManagement.SceneManager.LoadScene(loadingScene.Name, LoadSceneMode.Additive);
    }

    private void UnloadLoadingScene()
    {
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(loadingScene.Name);
    }

    private bool CheckSceneIsLoaded(SceneField sceneField)
    {
        return UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneField.Name).isLoaded;
    }
}
}

