using System;
using System.Collections.Generic;

public enum EInventoryItemType : byte
{
    None,
    RedApple,
    GreenApple,
    Lockpick,
    Sword,
    Pickaxe,
}

public interface IInventory
{
    EInventoryItemType[] Items { get; }

    int Length { get; }

    bool Add(EInventoryItemType item);

    bool Add(EInventoryItemType item, int startIndex);

    bool Add(EInventoryItemType item, int startIndex, int endIndex);

    bool RemoveAt(int index);

    bool Contains(EInventoryItemType item);

    int IndexOf(EInventoryItemType item);

    EInventoryItemType ItemAt(int index);

    void SetItemAt(int index, EInventoryItemType item);
}

public class Inventory : IInventory
{
    public event Action OnInventoryChanged;

    private EInventoryItemType[] _items;

    public EInventoryItemType[] Items
    {
        get => _items;
    }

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
        return Add(item, 0, _items.Length);
    }

    public bool Add(EInventoryItemType item, int startIndex)
    {
        return Add(item, startIndex, _items.Length);
    }

    public bool Add(EInventoryItemType item, int startIndex, int endIndex)
    {
        if (item == EInventoryItemType.None)
        {
            return false;
        }

        if (startIndex < 0 || startIndex >= _items.Length)
        {
            return false;
        }

        for (int i = startIndex; i < endIndex; i++)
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

    public void SetItemAt(int index, EInventoryItemType item)
    {
        _items[index] = item;
    }

    private void DispatchChangedEvent()
    {
        OnInventoryChanged?.Invoke();
    }
}

public class PlayerInventory : IInventory
{
    public static HashSet<EInventoryItemType> DefinedLargeItems = new HashSet<EInventoryItemType>
    {
        EInventoryItemType.Sword,
        EInventoryItemType.Pickaxe,
    };

    private Inventory _inventory;

    public EInventoryItemType[] Items
    {
        get => _inventory.Items;
    }

    public int Length => _inventory.Length;

    private readonly int _largeCapacity;

    public PlayerInventory(int largeCapacity, int smallCapacity)
    {
        _largeCapacity = largeCapacity;

        _inventory = new Inventory(largeCapacity + smallCapacity);
    }

    public bool Add(EInventoryItemType item)
    {
        return Add(item, 0, _inventory.Items.Length);
    }

    public bool Add(EInventoryItemType item, int startIndex)
    {
        return Add(item, startIndex, _inventory.Items.Length);
    }

    public bool Add(EInventoryItemType item, int startIndex, int endIndex)
    {
        if (DefinedLargeItems.Contains(item))
        {
            if (startIndex >= 0 && startIndex < _largeCapacity)
            {
                return _inventory.Add(item, startIndex, _largeCapacity);
            }
            else
            {
                return false;
            }
        }

        return _inventory.Add(item, _largeCapacity, endIndex);
    }

    public bool Contains(EInventoryItemType item)
    {
        return _inventory.Contains(item);
    }

    public int IndexOf(EInventoryItemType item)
    {
        return _inventory.IndexOf(item);
    }

    public EInventoryItemType ItemAt(int index)
    {
        return _inventory.ItemAt(index);
    }

    public bool RemoveAt(int index)
    {
        return _inventory.RemoveAt(index);
    }

    public void SetItemAt(int index, EInventoryItemType item)
    {
        _inventory.SetItemAt(index, item);
    }
}
