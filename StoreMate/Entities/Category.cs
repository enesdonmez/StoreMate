namespace StoreMate.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = default!;
        public bool CategoryStatus { get; set; }
    }
}
