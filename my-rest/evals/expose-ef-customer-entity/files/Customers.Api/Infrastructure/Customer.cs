namespace Customers.Api.Infrastructure;

public class Customer
{
    private int _internalRiskScore;

    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public string AuditToken { get; private set; } = null!;
    public int InternalRiskScore => _internalRiskScore;

    private Customer()
    {
    }
}
