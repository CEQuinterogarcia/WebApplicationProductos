using System.ComponentModel.DataAnnotations;

namespace WebApplicationProductos.Models
{
    public class Seller
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Phone]
        public string Phone { get; set; } = default!;
    }
}
