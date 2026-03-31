using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Wishlist
    {
        [Key]
        public int WishlistId { get; set; }

        public int UserId { get; set; } // FK to User
        public User User { get; set; }

        public ICollection<WishlistItem> WishlistItems { get; set; }
    }
}