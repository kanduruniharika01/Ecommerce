using System;
using System.Collections.Generic;

namespace ECommerce.Models
{
    public class Order
    {
        public int OrderId { get; set; }        // Primary Key
        public int UserId { get; set; }         // Customer placing order

        // -------- Shipping Details  --------
        public string ShippingName { get; set; }
        public string ShippingEmail { get; set; }
        public string ShippingPhone { get; set; }
        public string ShippingAddress { get; set; }
        public string ShippingCity { get; set; }
        public string ShippingPostalCode { get; set; }
        public string PaymentMethod { get; set; }

        // -------- Order Info --------
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }

        // -------- Navigation Property --------
        public ICollection<OrderItem> OrderItems { get; set; }
        public User User { get; set; }
    }
}
