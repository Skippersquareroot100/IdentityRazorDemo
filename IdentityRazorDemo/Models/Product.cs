using System.ComponentModel.DataAnnotations;

namespace IdentityRazorDemo.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Quatity { get; set; }
    }
}
