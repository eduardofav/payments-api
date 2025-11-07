namespace PagosAPI.Model
{
    public class FeeCP
    {
        public string title { get; set; }
        public double amount { get; set; }
    }

    public class ProductCP
    {
        public string name { get; set; }
        public int unitPrice { get; set; }
    }

    public class OrderCazaPagoResponse
    {
        public string orderId { get; set; }
        public double amount { get; set; }
        public string status { get; set; }
        public string method { get; set; }
        public List<FeeCP> fees { get; set; }
        public List<Taxes> taxes { get; set; }
        public List<ProductCP> products { get; set; }
        public DateTime createdDate { get; set; }
        public string createdBy { get; set; }
    }

    public class Taxes
    {
        public string tax { get; set; }
        public double amount { get; set; }
    }


}
