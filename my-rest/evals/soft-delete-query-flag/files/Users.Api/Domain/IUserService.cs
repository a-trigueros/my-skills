namespace Users.Api.Domain;

public interface IUserService
{
    bool DeleteUser(int userId);
    bool HideUser(int userId);
}
