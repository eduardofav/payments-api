using Microsoft.Extensions.DependencyInjection;
using PagosAPI.ExternalServices;
using PagosAPI.Model;

namespace PagosAPI.Services
{
    public class PaymentFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public PaymentFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public (IPayment service, string provider) GetHandler(Order order)
        {
            switch (order.Method)
            {
                case "Cash":
                    return (_serviceProvider.GetRequiredService<PagaFacilService>(), "PagaFacil");
                case "CreditCard":
                    if (order.Amount > 5000)
                        return (_serviceProvider.GetRequiredService<CazaPagosService>(), "CazaPagos");
                    return (_serviceProvider.GetRequiredService<PagaFacilService>(), "PagaFacil");
                case "Transfer":
                    return (_serviceProvider.GetRequiredService<CazaPagosService>(), "CazaPagos");
                default:
                    throw new NotSupportedException($"Payment method not supported: {order.Method}");
            }
        }

        public IPayment GetHandler(string provider)
        {
            switch (provider)
            {
                case "PagaFacil":
                    return _serviceProvider.GetRequiredService<PagaFacilService>();
                case "CazaPagos":
                    return _serviceProvider.GetRequiredService<CazaPagosService>();
                default:
                    throw new NotSupportedException($"Provider not supported: {provider}");
            }
        }
    }
}
