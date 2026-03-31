
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class WishlistItem
    {
        [Key]
        public int WishlistItemId { get; set; }

        public int WishlistId { get; set; } // FK to Wishlist
        public int ProductId { get; set; }  // FK to Product

        public Wishlist Wishlist { get; set; }
        public Product Product { get; set; }
    }
}
