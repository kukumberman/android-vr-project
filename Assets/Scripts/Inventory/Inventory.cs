using System;

public enum EInventoryItemType : byte
{
    None,
    RedApple,
    GreenApple,
    Lockpick,
}

public class Inventory
{
    public event Action OnInventoryChanged;

    private EInventoryItemType[] _items;

    public EInventoryItemType[] Array => _items;

    public int Length => _items.Length;

    public Inventory(int maxCapacity)
    {
        _items = new EInventoryItemType[maxCapacity];
    }

    public Inventory(EInventoryItemType[] items)
    {
        _items = items;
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

    public EInventoryItemType ItemAt(int index)
    {
        if (index < 0 || index >= _items.Length)
        {
            return EInventoryItemType.None;
        }

        return _items[index];
    }

    private void DispatchChangedEvent()
    {
        OnInventoryChanged?.Invoke();
    }
}
