using Injection;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    private const string kTempSceneName = "Scene Level 1";

    [SerializeField]
    private PlayerCameraController _menuCameraController;

    [SerializeField]
    private GameObject _playerPrefab;

    [Inject]
    private InventoryItemCollectionScriptableObject _itemCollection;

    private LocationLevelView _locationView;

    public void LoadScene()
    {
        NetworkManager.Singleton.SceneManager.OnLoadComplete -= SceneManager_OnLoadComplete;
        NetworkManager.Singleton.SceneManager.OnLoadComplete += SceneManager_OnLoadComplete;

        NetworkManager.Singleton.SceneManager.LoadScene(kTempSceneName, LoadSceneMode.Additive);
    }

    public void UnloadScene()
    {
        _locationView = null;
        var scene = SceneManager.GetSceneByName(kTempSceneName);
        SceneManager.UnloadSceneAsync(scene);
    }

    public void ToggleMenuCamera(bool active)
    {
        _menuCameraController.ResetEulerAngles();
        _menuCameraController.gameObject.SetActive(active);
    }

    private void SceneManager_OnLoadComplete(
        ulong clientId,
        string sceneName,
        LoadSceneMode loadSceneMode
    )
    {
        if (loadSceneMode != LoadSceneMode.Additive)
        {
            // Dima: OnLoadComplete called twice per client with different "loadSceneMode" param
            return;
        }

        if (NetworkManager.Singleton.IsServer)
        {
            if (clientId == 0)
            {
                _locationView = FindFirstObjectByType<LocationLevelView>();

                _itemCollection.Setup();

                _locationView.SpawnDynamicPickableItems(_itemCollection);

                // Dima: skip spawn on dedicated server
                if (!NetworkManager.Singleton.IsHost)
                {
                    return;
                }
            }

            SpawnPlayer(clientId);
        }
    }

    private void SpawnPlayer(ulong clientId)
    {
        var playerGameObject = Instantiate(_playerPrefab);

        var pointIndex = (int)clientId % _locationView.SpawnPoints.Length;
        var point = _locationView.SpawnPoints[pointIndex];
        playerGameObject.transform.position = point.position;

        // Dima: todo - apply rotation

        var networkObject = playerGameObject.GetComponent<NetworkObject>();
        networkObject.SpawnWithOwnership(clientId, true);
    }
}
