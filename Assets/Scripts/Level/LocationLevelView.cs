using Unity.Netcode;
using UnityEngine;

public sealed class LocationLevelView : MonoBehaviour
{
    [SerializeField]
    private Transform[] _spawnPoints;

    [SerializeField]
    private Transform _existingItemsContainer;

    [SerializeField]
    private Transform _runtimeItemsContainer;

    public Transform[] SpawnPoints => _spawnPoints;

    private NetworkObject _networkParentItemContainer;

    private void Awake()
    {
        _networkParentItemContainer = _runtimeItemsContainer.GetComponent<NetworkObject>();

        if (_networkParentItemContainer == null)
        {
            Debug.LogWarning(
                "NetworkObject component is not attached to runtime container, skipping spawn",
                this
            );
        }
    }

    public void SpawnDynamicPickableItems(InventoryItemCollectionScriptableObject collection)
    {
        if (_runtimeItemsContainer.childCount > 0)
        {
            Debug.LogWarning(
                "Child items are not allowed in runtime container, skipping spawn",
                this
            );
            return;
        }

        var existingItems = _existingItemsContainer.GetComponentsInChildren<InventoryItemBehaviour>(
            true
        );

        for (int i = 0; i < existingItems.Length; i++)
        {
            if (collection.TryGet(existingItems[i].ItemType, out var prefab))
            {
                SpawnPickableItemAt(
                    prefab,
                    existingItems[i].transform.position,
                    existingItems[i].transform.rotation
                );
            }
        }
    }

    public void CleanUpNetworkRuntimeItems()
    {
        for (int i = _runtimeItemsContainer.childCount - 1; i >= 0; i--)
        {
            var child = _runtimeItemsContainer.GetChild(i);
            child.GetComponent<NetworkObject>().Despawn();
        }
    }

    public void SpawnPickableItemAt(
        InventoryItemBehaviour prefab,
        Vector3 position,
        Quaternion rotation
    )
    {
        if (_networkParentItemContainer == null)
        {
            return;
        }

        var item = Instantiate(prefab, position, rotation);

        var networkObject = item.GetComponent<NetworkObject>();

        networkObject.Spawn(true);

        if (!networkObject.TrySetParent(_networkParentItemContainer))
        {
            Debug.LogWarning("Failied to parent network object", networkObject);
        }
    }
}
