using System.ComponentModel.DataAnnotations;

namespace E_Commerce_BackendApi.DtoModels
{
    public class ProductDto
    {
        public string Name { get; set; }
        [MaxLength(50)]
        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }
       
        public int categoryId { get; set; }
        public IFormFile Image { get; set; }
    }
}
