namespace Users.Api.Domain;

public interface IUserService
{
    void Deactivate(int userId);

    void WipePersonalData(int userId);
}
