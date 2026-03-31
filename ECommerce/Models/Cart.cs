using System.ComponentModel.DataAnnotations;
namespace ECommerce.Models
{
    public class Cart
    {
        [Key]
        
        public int CartId { get; set; }
        public int UserId { get; set; }//foreign key

        public User User { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
    }
}
