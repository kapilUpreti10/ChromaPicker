using Chromapick.Core.Models;

namespace Chromapick.Core;

public sealed class ColorHistoryManager
{
    private readonly List<ColorHistoryItem> _items = new();
    public int MaxHistorySize { get; set; } = 30;

    public IReadOnlyList<ColorHistoryItem> Items => _items.AsReadOnly();
    public IEnumerable<ColorHistoryItem> Favorites => _items.Where(i => i.IsFavorite);

    public ColorHistoryManager(IEnumerable<ColorHistoryItem>? initialItems = null, int maxHistorySize = 30)
    {
        MaxHistorySize = maxHistorySize > 0 ? maxHistorySize : 30;
        if (initialItems != null)
        {
            _items.AddRange(initialItems);
        }
    }

    public ColorHistoryItem AddColor(string hex, string label = "")
    {
        if (string.IsNullOrWhiteSpace(hex))
            throw new ArgumentException("Hex color cannot be empty.", nameof(hex));

        var normalizedHex = hex.Trim().ToUpperInvariant();

        // Check if exists
        var existing = _items.FirstOrDefault(i => string.Equals(i.Hex, normalizedHex, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            _items.Remove(existing);
            var updated = existing with
            {
                Timestamp = DateTime.UtcNow,
                Label = string.IsNullOrWhiteSpace(label) ? existing.Label : label
            };
            _items.Insert(0, updated);
            return updated;
        }

        var newItem = new ColorHistoryItem
        {
            Hex = normalizedHex,
            Label = label,
            Timestamp = DateTime.UtcNow
        };

        _items.Insert(0, newItem);
        TrimExcess();
        return newItem;
    }

    public bool ToggleFavorite(string id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item == null) return false;

        item.IsFavorite = !item.IsFavorite;
        return true;
    }

    public bool SetLabel(string id, string label)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item == null) return false;

        item.Label = label;
        return true;
    }

    public bool Remove(string id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        return item != null && _items.Remove(item);
    }

    public void ClearNonFavorites()
    {
        _items.RemoveAll(i => !i.IsFavorite);
    }

    public void ClearAll()
    {
        _items.Clear();
    }

    private void TrimExcess()
    {
        while (_items.Count > MaxHistorySize)
        {
            // Prefer removing oldest non-favorite first
            var oldestNonFav = _items.LastOrDefault(i => !i.IsFavorite);
            if (oldestNonFav != null)
            {
                _items.Remove(oldestNonFav);
            }
            else
            {
                _items.RemoveAt(_items.Count - 1);
            }
        }
    }
}
