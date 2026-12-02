namespace Checkouts;

// Ports de sortie. Les doublons en mémoire des tests jouent le stock et
// la passerelle de paiement.
public interface IInventory
{
    void Reserve(string sku, int quantity);

    // Compensation d'une réservation : libère le stock réservé.
    void Release(string sku, int quantity);
}

public interface IPaymentGateway
{
    // Échec métier du paiement : lève PaymentFailedException.
    // Respecte le jeton : lève OperationCanceledException s'il est déclenché.
    void Charge(decimal amount, string reference, CancellationToken cancellationToken);
}

public sealed class PaymentFailedException : Exception
{
    public PaymentFailedException(string reason) : base(reason) { }
}

public sealed class ReservationFailedException : Exception
{
    public ReservationFailedException(string message) : base(message) { }
}

public sealed class CheckoutService
{
    private readonly IInventory _inventory;
    private readonly IPaymentGateway _payments;

    public CheckoutService(IInventory inventory, IPaymentGateway payments)
    {
        _inventory = inventory;
        _payments = payments;
    }

    public void Checkout(string sku, int quantity, decimal amount, CancellationToken cancellationToken)
    {
        _inventory.Reserve(sku, quantity);

        try
        {
            _payments.Charge(amount, sku, cancellationToken);
        }
        catch (Exception)
        {
            // On défait ce qu'on avait réservé, quel que soit le problème.
            _inventory.Release(sku, quantity);
            throw new ReservationFailedException($"Le checkout a échoué pour '{sku}'.");
        }
    }
}
