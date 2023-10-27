using System;
using System.Collections.Generic;

public enum EInventoryItemType
{
    None,
    RedApple,
    GreenApple,
}

public class Inventory
{
    public event Action OnInventoryChanged;

    private readonly EInventoryItemType[] _items;

    public IList<EInventoryItemType> Items => Array.AsReadOnly(_items);

    public Inventory(int maxCapacity)
    {
        _items = new EInventoryItemType[maxCapacity];
    }

    public bool Add(EInventoryItemType item)
    {
        if (item == EInventoryItemType.None)
        {
            return false;
        }

        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == EInventoryItemType.None)
            {
                _items[i] = item;

                DispatchChangedEvent();

                return true;
            }
        }

        return false;
    }

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Length)
        {
            return false;
        }

        if (_items[index] == EInventoryItemType.None)
        {
            return false;
        }

        _items[index] = EInventoryItemType.None;

        DispatchChangedEvent();

        return true;
    }

    public bool Contains(EInventoryItemType item)
    {
        if (item == EInventoryItemType.None)
        {
            return false;
        }

        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == item)
            {
                return true;
            }
        }

        return false;
    }

    public int IndexOf(EInventoryItemType item)
    {
        if (item == EInventoryItemType.None)
        {
            return -1;
        }

        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == item)
            {
                return i;
            }
        }

        return -1;
    }

    private void DispatchChangedEvent()
    {
        OnInventoryChanged?.Invoke();
    }
}
