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
    EInventoryItemType[] Items { get; set; }

    int Length { get; }

    bool Add(EInventoryItemType item);

    bool RemoveAt(int index);

    bool Contains(EInventoryItemType item);

    int IndexOf(EInventoryItemType item);

    EInventoryItemType ItemAt(int index);
}

public class Inventory : IInventory
{
    public event Action OnInventoryChanged;

    private EInventoryItemType[] _items;

    public EInventoryItemType[] Items
    {
        get => _items;
        set => _items = value;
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

public class PlayerInventory : IInventory
{
    public static HashSet<EInventoryItemType> DefinedLargeItems = new HashSet<EInventoryItemType>
    {
        EInventoryItemType.Sword,
        EInventoryItemType.Pickaxe,
    };

    private Inventory _largeInventory;
    private Inventory _smallInventory;

    public EInventoryItemType[] Items
    {
        get
        {
            var list = new List<EInventoryItemType>();
            list.AddRange(_largeInventory.Items);
            list.AddRange(_smallInventory.Items);
            return list.ToArray();
        }
        set
        {
            var array = value;
            var large = new EInventoryItemType[_largeInventory.Length];
            var small = new EInventoryItemType[_smallInventory.Length];

            Array.Copy(array, 0, large, 0, large.Length);
            Array.Copy(array, large.Length, small, 0, small.Length);

            _largeInventory.Items = large;
            _smallInventory.Items = small;
        }
    }

    public int Length => _largeInventory.Length + _smallInventory.Length;

    public PlayerInventory(int largeCapacity, int smallCapacity)
    {
        _largeInventory = new Inventory(largeCapacity);
        _smallInventory = new Inventory(smallCapacity);
    }

    public bool Add(EInventoryItemType item)
    {
        if (DefinedLargeItems.Contains(item))
        {
            return _largeInventory.Add(item);
        }

        return _smallInventory.Add(item);
    }

    public bool Contains(EInventoryItemType item)
    {
        if (DefinedLargeItems.Contains(item))
        {
            return _largeInventory.Contains(item);
        }

        return _smallInventory.Contains(item);
    }

    public int IndexOf(EInventoryItemType item)
    {
        if (DefinedLargeItems.Contains(item))
        {
            return _largeInventory.IndexOf(item);
        }

        return _smallInventory.IndexOf(item);
    }

    public EInventoryItemType ItemAt(int index)
    {
        if (index >= 0 && index < _largeInventory.Length)
        {
            return _largeInventory.ItemAt(index);
        }

        var idx = index - _largeInventory.Length;
        return _smallInventory.ItemAt(idx);
    }

    public bool RemoveAt(int index)
    {
        if (index >= 0 && index < _largeInventory.Length)
        {
            return _largeInventory.RemoveAt(index);
        }

        var idx = index - _largeInventory.Length;
        return _smallInventory.RemoveAt(idx);
    }
}
