namespace Items.Api.Domain;

public sealed record Item(int Id, string Name, string Description, ItemStatus Status);
