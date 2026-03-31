using ECommerce.Enums;
using System.ComponentModel.DataAnnotations;
namespace ECommerce.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get;set; }
        [Required]
        public string Password { get;set; }
        [Required]
        public string Email { get;set; }
        
        public string? Phone { get;set; } = string.Empty;
        public UserRole Role {  get; set; }

        public bool isActive { get; set; } = true;

        //navigation properties
        public ICollection<Order> Orders { get; set; }

        public Customer? Customer { get; set; }
        public Manager? Manager { get; set; }

        public Cart Cart { get; set; }
        public Wishlist Wishlist { get; set; }
    }
}
