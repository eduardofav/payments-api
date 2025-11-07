namespace PagosAPI.Model
{
    public class Fee
    {
        public string name { get; set; }
        public decimal amount { get; set; }
    }

    public class ProductPF
    {
        public string name { get; set; }
        public int unitPrice { get; set; }
    }

    public class OrderPagaFacilResponse
    {
        public string orderId { get; set; }
        public int amount { get; set; }
        public string status { get; set; }
        public string method { get; set; }
        public List<Fee> fees { get; set; }
        public List<ProductPF> products { get; set; }
        public DateTime createdDate { get; set; }
        public string createdBy { get; set; }
    }

}
