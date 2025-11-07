using PagosAPI.Helpers;
using PagosAPI.Model;

namespace PagosAPI.ExternalServices
{
    public class CazaPagosService : IPayment
    {
        private readonly string _url = "https://app-caza-chg-aviva.azurewebsites.net";

        
        public async Task<Order> CreateOrder(Order order)
        {
            var response = await HttpHelper.PostAsync<Order, OrderCazaPagoResponse>($"{_url}/order", order);

            order.OrderId = response.orderId;
            order.Status = response.status;
            order.Fee = Convert.ToDecimal(response.fees.FirstOrDefault(t => t.title.Equals("Sales Commision"))?.amount);

            return order;
        }

        public async Task CancelOrder(string orderId)
        {
            await HttpHelper.PutAsync($"{_url}/cancellation?id={orderId}");
        }

        public async Task PayOder(string orderId)
        {
            await HttpHelper.PutAsync($"{_url}/payment?id={orderId}");
        }
    }
}
