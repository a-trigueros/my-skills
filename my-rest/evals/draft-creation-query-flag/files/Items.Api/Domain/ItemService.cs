namespace Items.Api.Domain;

public sealed class ItemService : IItemService
{
    private readonly Dictionary<int, Item> _items = new();
    private int _nextId;

    public Item Create(string name, string description, bool asDraft)
    {
        var status = asDraft ? ItemStatus.Draft : ItemStatus.Published;
        var item = new Item(++_nextId, name, description, status);
        _items[item.Id] = item;
        return item;
    }
}
