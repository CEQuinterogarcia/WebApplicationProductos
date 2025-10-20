using System.ComponentModel.DataAnnotations;

namespace WebApplicationProductos.Models
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }

        public Guid BuyerId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }

        // Navigation
        public Buyer? Buyer { get; set; }
        public Product? Product { get; set; }

    }
}
