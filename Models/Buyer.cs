using System.ComponentModel.DataAnnotations;

namespace WebApplicationProductos.Models
{
    public class Buyer
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = default!;
    }
}
