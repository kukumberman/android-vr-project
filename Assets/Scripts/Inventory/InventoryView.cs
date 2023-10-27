using System.Collections.Generic;
using UnityEngine;

public sealed class InventoryView : MonoBehaviour
{
    [SerializeField]
    private InventoryItemBehaviour[] _prefabs;

    [SerializeField]
    private Transform _origin;

    [SerializeField]
    private GridPlacement _grid;

    private InventoryItemBehaviour[] _slots;

    private Dictionary<EInventoryItemType, InventoryItemBehaviour> _map;

    private void OnDrawGizmos()
    {
        if (_origin == null)
        {
            return;
        }

        var radius = _grid.ChunkSize * 0.5f;

        for (int i = 0; i < _grid.GridSize.x; i++)
        {
            var pos = GetPositionAt(i);
            Gizmos.DrawWireSphere(pos, radius);
        }
    }

    public void Setup(int maxCapacity)
    {
        _grid.GridSize.x = maxCapacity;
        _grid.GridSize.y = 1;

        _slots = new InventoryItemBehaviour[maxCapacity];

        _map = new Dictionary<EInventoryItemType, InventoryItemBehaviour>();

        for (int i = 0; i < _prefabs.Length; i++)
        {
            var prefab = _prefabs[i];
            _map[prefab.ItemType] = prefab;
        }
    }

    public void UpdateVisual(IList<EInventoryItemType> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (_slots[i] == null && items[i] != EInventoryItemType.None)
            {
                CreateNewAt(items[i], i);
            }

            if (
                items[i] != EInventoryItemType.None
                && _slots[i] != null
                && _slots[i].ItemType != items[i]
            )
            {
                Destroy(_slots[i].gameObject);

                CreateNewAt(items[i], i);
            }
        }
    }

    public void Clear()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] != null)
            {
                Destroy(_slots[i].gameObject);
            }
        }
    }

    private Vector3 GetPositionAt(int index)
    {
        var pos2d = _grid.GetPosition(index, 0);
        return _origin.TransformPoint(pos2d);
    }

    private void CreateNewAt(EInventoryItemType type, int index)
    {
        var pos = GetPositionAt(index);
        var instance = Instantiate(_map[type], _origin);
        instance.FixMe_InsideInventory = true;
        instance.FixMe_SlotIndex = index;
        _slots[index] = instance;
        instance.transform.position = pos;
    }
}
