namespace ECommerce.Models
{
    public class ProductImage
    {
        public int ProductImageId { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }

        // NEW
        public string ImageType { get; set; } // Main, Gallery, Thumbnail, SizeChart
        public Product Product { get; set; }
    }
}
