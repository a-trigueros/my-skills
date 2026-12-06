namespace Orders.Api.Domain;

public interface IOrderService
{
    void CancelOrder(int orderId);
}
