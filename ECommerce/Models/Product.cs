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
        [Required]
        public string ImageUrl1 { get; set; }
        public string ImageUrl2 { get; set; }
        public string ImageUrl3 { get; set; }
        public string ImageUrl4 { get; set; }
        public string ImageUrl5 { get; set; }
        public string ImageUrl6 { get; set; }
        public string ImageUrl7 { get; set; }



        public bool isActive { get; set; } = true;

        public int CategoryId { get; set; }//foreign key

        public Category Category { get; set; }

        //navigation properties
        public ICollection<OrderItem> OrderItems { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<WishlistItem> WishlistItems { get; set; }

        //public ICollection<ProductImage> Images { get; set; }
        //public ICollection<ProductFeature> Features { get; set; }


        //public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        //public ICollection<ProductFeature> Features { get; set; } = new List<ProductFeature>();

    }
}
