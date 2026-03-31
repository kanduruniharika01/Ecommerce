using ECommerce.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models

{
    public class Manager
    {
        [Key]
        public int ManagerId { get; set; }
        
        public string? Name { get; set; }


        public User Manage {  get; set; }

        public ICollection<Product> Products { get; set; }

    }
}
