using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class InventoryItemCollectionScriptableObject : ScriptableObject
{
    [SerializeField]
    private InventoryItemBehaviour[] _prefabs;

    private Dictionary<EInventoryItemType, InventoryItemBehaviour> _map;

    public void Setup()
    {
        if (_map != null)
        {
            return;
        }

        _map = new Dictionary<EInventoryItemType, InventoryItemBehaviour>(_prefabs.Length);

        for (int i = 0; i < _prefabs.Length; i++)
        {
            _map.Add(_prefabs[i].ItemType, _prefabs[i]);
        }
    }

    public bool TryGet(EInventoryItemType type, out InventoryItemBehaviour prefab)
    {
        if (_map.TryGetValue(type, out prefab))
        {
            return true;
        }

        return false;
    }
}
