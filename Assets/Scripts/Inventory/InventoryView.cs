using System.Collections.Generic;
using UnityEngine;

public sealed class InventoryView : MonoBehaviour
{
    [SerializeField]
    private InventoryItemBehaviour[] _prefabs;

    [SerializeField]
    private Transform[] _slots;

    [SerializeField]
    private float _slotItemScale;

    [Header("Debug")]
    [SerializeField]
    private bool _debugDrawGizmo;

    [SerializeField]
    private float _debugGizmoRadius;

    private InventoryItemBehaviour[] _existingItems;

    private Dictionary<EInventoryItemType, InventoryItemBehaviour> _map;

    public int SlotsCount => _slots.Length;

    private void OnDrawGizmos()
    {
        if (_debugDrawGizmo)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                Gizmos.DrawWireSphere(_slots[i].position, _debugGizmoRadius);
            }
        }
    }

    public void Setup(int maxCapacity)
    {
        _existingItems = new InventoryItemBehaviour[maxCapacity];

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
            if (_existingItems[i] == null && items[i] != EInventoryItemType.None)
            {
                CreateNewAt(items[i], i);
            }

            if (
                items[i] != EInventoryItemType.None
                && _existingItems[i] != null
                && _existingItems[i].ItemType != items[i]
            )
            {
                Destroy(_existingItems[i].gameObject);

                CreateNewAt(items[i], i);
            }
        }
    }

    public void Clear()
    {
        for (int i = 0; i < _existingItems.Length; i++)
        {
            if (_existingItems[i] != null)
            {
                Destroy(_existingItems[i].gameObject);
            }
        }
    }

    private void CreateNewAt(EInventoryItemType type, int index)
    {
        var instance = Instantiate(_map[type], _slots[index]);
        instance.FixMe_InsideInventory = true;
        instance.FixMe_SlotIndex = index;
        _existingItems[index] = instance;
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localScale = Vector3.one * _slotItemScale;
    }
}
