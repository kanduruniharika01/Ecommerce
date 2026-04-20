namespace ECommerce.Entities
{
    public class CreateProductDto
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ProductDescription { get; set; }
        public int CategoryId { get; set; }

        public List<string> Images { get; set; }
        public List<string> Features { get; set; }
    }

}
