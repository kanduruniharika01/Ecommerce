using System.ComponentModel.DataAnnotations;
namespace ECommerce.Models
{
    public class Product
    {

        [Key]
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; }

        public string? ProductDescription { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Stockquantity { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        public bool isActive { get; set; } = true;

        public int CategoryId { get; set; }//foreign key

        public Category Category { get; set; }

        //navigation properties
        public ICollection<OrderItem> OrderItems { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<WishlistItem> WishlistItems { get; set; }

    }
}
