using System.Collections.Generic;
using Injection;
using UnityEngine;

public sealed class InventoryView : MonoBehaviour
{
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

    private InventoryItemCollectionScriptableObject _itemCollection;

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

    private void SetupIfNeeded(int maxCapacity)
    {
        if (_existingItems == null)
        {
            _existingItems = new InventoryItemBehaviour[maxCapacity];
            _itemCollection = Context.Current.Get<InventoryItemCollectionScriptableObject>();
        }
    }

    public void UpdateVisual(IList<EInventoryItemType> items)
    {
        SetupIfNeeded(items.Count);

        for (int i = 0; i < items.Count; i++)
        {
            if (_existingItems[i] == null && items[i] != EInventoryItemType.None)
            {
                CreateNewAt(items[i], i);

                continue;
            }

            if (_existingItems[i] != null && items[i] == EInventoryItemType.None)
            {
                ClearAt(i);

                continue;
            }

            if (
                items[i] != EInventoryItemType.None
                && _existingItems[i] != null
                && _existingItems[i].ItemType != items[i]
            )
            {
                ClearAt(i);

                CreateNewAt(items[i], i);
            }
        }
    }

    public void Clear()
    {
        for (int i = 0; i < _existingItems.Length; i++)
        {
            ClearAt(i);
        }
    }

    private void CreateNewAt(EInventoryItemType type, int index)
    {
        if (!_itemCollection.TryGet(type, out var prefab))
        {
            Debug.Log($"Prefab not found for item {type}");
            return;
        }

        var instance = Instantiate(prefab, _slots[index]);
        instance.FixMe_InsideInventory = true;
        instance.FixMe_SlotIndex = index;
        _existingItems[index] = instance;
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localScale = Vector3.one * _slotItemScale;
    }

    private void ClearAt(int index)
    {
        if (_existingItems[index] != null)
        {
            Destroy(_existingItems[index].gameObject);
            _existingItems[index] = null;
        }
    }
}
