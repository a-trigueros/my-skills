namespace Users.Api.Domain;

public sealed class UserService : IUserService
{
    private readonly Dictionary<int, User> _users = new()
    {
        [1] = new User(1, "Ada Lovelace", IsHidden: false),
        [2] = new User(2, "Alan Turing", IsHidden: false),
        [3] = new User(3, "Grace Hopper", IsHidden: true),
    };

    public bool DeleteUser(int userId) => _users.Remove(userId);

    public bool HideUser(int userId)
    {
        if (!_users.TryGetValue(userId, out var user)) return false;
        _users[userId] = user with { IsHidden = true };
        return true;
    }
}
