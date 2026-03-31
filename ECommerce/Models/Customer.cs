using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        
        public string? Phone { get; set; }
        public User Cust { get; set; }


    }
}
