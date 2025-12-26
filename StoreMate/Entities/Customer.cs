namespace StoreMate.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = default!;
        public string CustomerSurname { get; set; } = default!;
        public string CustomerCity { get; set; } = default!;
        public string CustomerDistrict { get; set; } = default!;
        public decimal CustomerBalance { get; set; }
        public string? CustomerImageUrl { get; set; } 
    }
}
