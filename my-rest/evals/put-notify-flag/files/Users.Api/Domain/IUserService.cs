namespace Users.Api.Domain;

public interface IUserService
{
    void UpdateProfile(int userId, UserProfile profile, bool notify);
}
