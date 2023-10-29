using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    public event Action OnLevelLoaded;

    private const int kTempSceneIndex = 1;

    // Dima: fetch points from location scene, instead of storing it here

    [SerializeField]
    private Transform _pointMenu;

    [SerializeField]
    private Transform _pointGameplay;

    private Coroutine _coroutine;

    private Scene _loadedScene;

    public Transform PointMenu => _pointMenu;

    public Transform PointGameplay => _pointGameplay;

    public void LoadScene()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;

        _coroutine = StartCoroutine(MyCoroutine());
    }

    public void UnloadScene()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;

        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }

        if (_loadedScene.IsValid())
        {
            SceneManager.UnloadSceneAsync(_loadedScene, UnloadSceneOptions.None);
        }
    }

    private IEnumerator MyCoroutine()
    {
        var operation = SceneManager.LoadSceneAsync(kTempSceneIndex, LoadSceneMode.Additive);
        yield return operation;
        OnLevelLoaded.SafeInvoke();
    }

    private void SceneManager_sceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _loadedScene = scene;
    }
}
