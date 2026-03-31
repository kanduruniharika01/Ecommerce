namespace ECommerce.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }  // Primary Key

        public int OrderId { get; set; }
        public Order Order { get; set; }   
        public Product Product { get; set; }// Navigation Property

        public int ProductId { get; set; }    // FK to product
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}