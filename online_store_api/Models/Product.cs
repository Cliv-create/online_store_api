using System.ComponentModel.DataAnnotations;

namespace online_store_api.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0.01, 1000000.00)]
        public decimal Price { get; set; }
    }
}
