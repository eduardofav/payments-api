
using PagosAPI.Model;
using System.Text.Json;

namespace PagosAPI.Services
{
    public class OrderService
    {
        private readonly PaymentFactory _paymentFactory;
        public OrderService(PaymentFactory paymentFactory) { 
            _paymentFactory = paymentFactory;
        }

        private readonly string dataFile = "Data/datos.json";
        public async Task<List<Order>> GetOrders(string orderId = null)
        {   
            var json = await File.ReadAllTextAsync(dataFile);
            var result = JsonSerializer.Deserialize<List<Order>>(json);

            if (!String.IsNullOrEmpty(orderId)) {
                result = result.Where(t => t.OrderId == orderId).ToList();  
            }

            return result;
        }

        internal async Task<Order> PostOrder(Order request)
        {
            var factory = _paymentFactory.GetHandler(request);
            request.Provider = factory.provider;

            var payResponse = await factory.service.CreateOrder(request);


            var orders = await GetOrders();

            orders.Add(payResponse);
            await File.WriteAllTextAsync(dataFile, JsonSerializer.Serialize(orders));

            return payResponse;
        }

        internal async Task PayOrder(string orderId, string provider)
        {
            var payService = _paymentFactory.GetHandler(provider);

            await payService.PayOder(orderId);

            await UpdateStatusOrder(orderId, "Paid");
        }

        
        internal async Task CancelOrder(string orderId, string provider)
        {
            var payService = _paymentFactory.GetHandler(provider);

            await payService.CancelOrder(orderId);

            await UpdateStatusOrder(orderId, "Cancelled");
        }

        private async Task UpdateStatusOrder(string orderId, string status)
        {
            var orders = await GetOrders();

            var o = orders.FirstOrDefault(o => o.OrderId == orderId);
            if(o != null)
            {
                o.Status = status;
            }

            await File.WriteAllTextAsync(dataFile, JsonSerializer.Serialize(orders));
        }
    }
}
