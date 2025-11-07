using PagosAPI.Helpers;
using PagosAPI.Model;

namespace PagosAPI.ExternalServices
{
    public class PagaFacilService : IPayment
    {
        private readonly string _url = "https://app-paga-chg-aviva.azurewebsites.net";

        
        public async Task<Order> CreateOrder(Order order)
        {
            order.Method = order.Method == "CreditCard" ? "Card" : order.Method;

            var response = await HttpHelper.PostAsync<Order,OrderPagaFacilResponse>($"{_url}/order", order);

            order.OrderId = response.orderId;
            order.Status = response.status;
            order.Fee = Convert.ToDecimal(response.fees.FirstOrDefault(t => t.name.Equals("Sales Commision"))?.amount);
            
            return order;
        }

        public async Task CancelOrder(string orderId)
        {
            await HttpHelper.PutAsync($"{_url}/cancel?id={orderId}");
        }

        public async Task PayOder(string orderId)
        {
            await HttpHelper.PutAsync($"{_url}/pay?id={orderId}");
        }
    }
}
