namespace Users.Api.Domain;

public sealed class UserService : IUserService
{
    private readonly Dictionary<int, UserProfile> _profiles = new()
    {
        [1] = new UserProfile("Amina Bernard", "amina.bernard@example.com"),
        [2] = new UserProfile("Chloe Durand", "chloe.durand@example.com"),
    };

    private readonly List<string> _changeNotifications = [];

    public void UpdateProfile(int userId, UserProfile profile, bool notify)
    {
        var existing = _profiles[userId];
        _profiles[userId] = profile;

        if (notify)
            _changeNotifications.Add(existing.Email);
    }
}
