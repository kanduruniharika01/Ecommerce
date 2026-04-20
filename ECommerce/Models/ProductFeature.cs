namespace ECommerce.Models
{
    public class ProductFeature
    {
        public int ProductFeatureId { get; set; }
        public int ProductId { get; set; }

        public string Feature { get; set; }

        // NEW
        public string FeatureType { get; set; } // Highlight, Specification, Warranty
        public Product Product { get; set; }
    }
}
