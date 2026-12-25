using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<ItemData> items = new List<ItemData>();

    public PlayerStats playerStats;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    private void Start() => RecalculateStats();

    public void AddItem(ItemData item)
    {
        if (item == null)
            return;

        items.Add(item);
        JournalEntry.Discover(JournalEntry.Kind.Item, item);
        RecalculateStats();
        GetComponent<Health>().Heal(item.heal);
    }

    public void RemoveItem(ItemData item)
    {
        if (items.Contains(item))
        {
            items.Remove(item);
            RecalculateStats();
        }
    }

    public bool HasItem(ItemData item)
    {
        return items.Contains(item);
    }

    public void RecalculateStats()
    {
        playerStats.Recalculate(items);
    }
}
