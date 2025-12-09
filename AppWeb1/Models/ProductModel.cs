using System.ComponentModel.DataAnnotations;

namespace AppWeb1.Models
{
    public class ProductModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(maximumLength: 20, ErrorMessage = "Puñeta, eso es muy largo")]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

    }
}
