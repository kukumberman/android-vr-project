using Injection;
using UnityEngine;

public sealed class PlayerHandSlotBehaviour : MonoBehaviour
{
    [SerializeField]
    private Transform _itemInHandContainer;

    private InventoryItemCollectionScriptableObject _itemCollection;

    private GameObject _currentItemInHand;
    private EInventoryItemType _currentHandItemType;

    private void Awake()
    {
        _itemCollection = Context.Current.Get<InventoryItemCollectionScriptableObject>();
    }

    public void SetActiveItem(EInventoryItemType type)
    {
        if (_currentItemInHand == null && type != EInventoryItemType.None)
        {
            _currentHandItemType = type;
            CreateHandItem();
        }
        else if (_currentItemInHand != null && type == EInventoryItemType.None)
        {
            DestroyHandItem();
            _currentHandItemType = EInventoryItemType.None;
        }
        else if (
            _currentItemInHand != null
            && type != EInventoryItemType.None
            && type != _currentHandItemType
        )
        {
            DestroyHandItem();
            _currentHandItemType = type;
            CreateHandItem();
        }
    }

    private void CreateHandItem()
    {
        if (_itemCollection.TryGet(_currentHandItemType, out var prefab))
        {
            _currentItemInHand = Instantiate(prefab, _itemInHandContainer).gameObject;
            _currentItemInHand.transform.localPosition = Vector3.zero;

            var collider = _currentItemInHand.GetComponent<Collider>();
            Destroy(collider);
        }
    }

    private void DestroyHandItem()
    {
        if (_currentItemInHand != null)
        {
            Destroy(_currentItemInHand.gameObject);
            _currentItemInHand = null;
        }
    }
}
