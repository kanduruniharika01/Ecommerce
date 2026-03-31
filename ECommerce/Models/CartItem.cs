using System.ComponentModel.DataAnnotations;
namespace ECommerce.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }
        [Required]
        public int Quantity { get; set; }

        public int CartId { get; set; }//foreign key
        public int ProductId { get; set; }//foreign key


        //navigation
        public Cart Cart { get; set; }
        public Product Product { get; set; }

    }
}
