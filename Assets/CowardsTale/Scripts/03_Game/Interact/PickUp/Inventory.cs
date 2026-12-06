using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> items = new Dictionary<string, int>();

    public int GetItemCount(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
            return 0;

        return items.TryGetValue(itemId, out int count) ? count : 0;
    }

    public bool TryAddItem(string itemId, int amount)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            return false;

        int currentCount = GetItemCount(itemId);
        if (amount > int.MaxValue - currentCount)
            return false;

        items[itemId] = currentCount + amount;
        return true;
    }
}