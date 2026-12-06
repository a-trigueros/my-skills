namespace Users.Api.Domain;

public sealed record User(int Id, string Name, string Email, bool IsActive);
