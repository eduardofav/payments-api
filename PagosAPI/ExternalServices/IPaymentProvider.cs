using PagosAPI.Model;

namespace PagosAPI.ExternalServices
{
    public interface IPaymentProvider
    {
        Task<Order> CreateOrder(Order order);
        Task CancelOrder(string orderId);
        Task PayOder(string orderId);

    }
}
