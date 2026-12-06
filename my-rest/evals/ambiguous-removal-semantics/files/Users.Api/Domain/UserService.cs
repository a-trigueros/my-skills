namespace Users.Api.Domain;

public sealed class UserService : IUserService
{
    private readonly Dictionary<int, User> _users = new()
    {
        [1] = new User(1, "Ada Lovelace", "ada@example.com", true),
        [2] = new User(2, "Alan Turing", "alan@example.com", true),
    };

    public void Deactivate(int userId)
    {
        _users[userId] = _users[userId] with { IsActive = false };
    }

    public void WipePersonalData(int userId)
    {
        _users[userId] = _users[userId] with { Name = "ANONYMIZED", Email = string.Empty, IsActive = false };
    }
}
