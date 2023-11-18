using Injection;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField]
    private UnityEditor.SceneAsset _sceneAsset;
#endif

    [SerializeField]
    private string _gameplaySceneName;

    [SerializeField]
    private PlayerCameraController _menuCameraController;

    [SerializeField]
    private GameObject _playerPrefab;

    [Inject]
    private InventoryItemCollectionScriptableObject _itemCollection;

    [Inject]
    private NetworkInventoryManager _inventoryManager;

    private LocationLevelView _locationView;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_sceneAsset != null)
        {
            _gameplaySceneName = _sceneAsset.name;
        }
    }
#endif

    public void LoadScene()
    {
        //NetworkManager.Singleton.OnClientConnectedCallback += Singleton_OnClientConnectedCallback;
        NetworkManager.Singleton.OnClientDisconnectCallback += Singleton_OnClientDisconnectCallback;

        NetworkManager.Singleton.SceneManager.OnLoadComplete -= SceneManager_OnLoadComplete;
        NetworkManager.Singleton.SceneManager.OnLoadComplete += SceneManager_OnLoadComplete;

        NetworkManager.Singleton.SceneManager.LoadScene(_gameplaySceneName, LoadSceneMode.Additive);
    }

    public void UnloadScene()
    {
        //NetworkManager.Singleton.OnClientConnectedCallback -= Singleton_OnClientConnectedCallback;
        NetworkManager.Singleton.OnClientDisconnectCallback -= Singleton_OnClientDisconnectCallback;

        _locationView = null;
        var scene = SceneManager.GetSceneByName(_gameplaySceneName);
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

    private void Singleton_OnClientConnectedCallback(ulong client)
    {
        if (!NetworkManager.Singleton.IsServer)
        {
            return;
        }

        // on host: is not called for host with current control flow

        if (NetworkManager.Singleton.ConnectedClients.Count == 1)
        {
            _locationView.SpawnDynamicPickableItems(_itemCollection);
        }
    }

    private void Singleton_OnClientDisconnectCallback(ulong client)
    {
        if (!NetworkManager.Singleton.IsServer)
        {
            return;
        }

        // Dima: cleanup on dedicated server
        // https://forum.unity.com/threads/connectedclients-count-doesnt-updated-after-onclientdisconnectcallback.1414095/
        // https://issuetracker.unity3d.com/issues/netcode-netcode-not-calling-the-method-when-closing-built-client

        if (NetworkManager.Singleton.ConnectedClientsIds.Count == 1)
        {
            _locationView.CleanUpNetworkRuntimeItems();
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
        networkObject.SpawnAsPlayerObject(clientId, true);

        var networkPlayer = playerGameObject.GetComponent<NetworkPlayerController>();

        var inventory = _inventoryManager.CreateEmptyInventory();
        NetworkInventoryManager.FillListFromInventory(inventory, networkPlayer.InventoryItems);
    }
}
