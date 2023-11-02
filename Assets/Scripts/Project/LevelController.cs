using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    public event Action OnLevelLoaded;

    private const int kTempSceneIndex = 1;

    [SerializeField]
    private PlayerController _playerPrefab;

    [SerializeField]
    private PlayerCameraController _menuCameraController;

    private Coroutine _coroutine;

    private Scene _loadedScene;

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

    public PlayerController SpawnLocalPlayer()
    {
        var player = Instantiate(_playerPrefab);

        var locationView = FindFirstObjectByType<LocationLevelView>();
        player.PlaceAtPoint(locationView.SpawnPoints[0]);

        return player;
    }

    public void DestroyLocalPlayer(PlayerController player)
    {
        Destroy(player.gameObject);
    }

    public void ToggleMenuCamera(bool active)
    {
        _menuCameraController.ResetEulerAngles();

        _menuCameraController.gameObject.SetActive(active);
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
