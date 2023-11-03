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

        var networkParent = _runtimeItemsContainer.GetComponent<NetworkObject>();

        if (networkParent == null)
        {
            Debug.LogWarning(
                "NetworkObject component is not attached to runtime container, skipping spawn",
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
                var item = Instantiate(
                    prefab,
                    existingItems[i].transform.position,
                    existingItems[i].transform.rotation
                );

                var networkObject = item.GetComponent<NetworkObject>();

                networkObject.Spawn(true);

                if (!networkObject.TrySetParent(networkParent))
                {
                    Debug.LogWarning("Failied to parent network object", networkObject);
                }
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
}
