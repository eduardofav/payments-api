namespace PagosAPI.Model
{
    public class Order
    {
        public string OrderId { get; set; }
        public string Method { get; set; }
        public List<Product> Products { get; set; }
        public int Amount { get; set; }
        public string Status { get; set; }
        public decimal Fee { get; set; }
        public string Provider { get; set; }

    }
}
