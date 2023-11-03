using Unity.Netcode;
using UnityEngine;

public sealed class LocationLevelView : MonoBehaviour
{
    [SerializeField]
    private Transform[] _spawnPoints;

    [SerializeField]
    private Transform _itemsContainer;

    public Transform[] SpawnPoints => _spawnPoints;

    public void SpawnDynamicPickableItems(InventoryItemCollectionScriptableObject collection)
    {
        var existingItems = _itemsContainer.GetComponentsInChildren<InventoryItemBehaviour>(true);

        for (int i = 0; i < existingItems.Length; i++)
        {
            if (collection.TryGet(existingItems[i].ItemType, out var prefab))
            {
                var item = Instantiate(
                    prefab,
                    existingItems[i].transform.position,
                    existingItems[i].transform.rotation
                );

                item.GetComponent<NetworkObject>().Spawn(true);
            }
        }
    }
}
