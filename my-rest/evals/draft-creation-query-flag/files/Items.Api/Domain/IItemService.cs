namespace Items.Api.Domain;

public interface IItemService
{
    Item Create(string name, string description, bool asDraft);
}
