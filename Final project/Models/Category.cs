using System.ComponentModel.DataAnnotations;

namespace Final_project.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        // العلاقة: تصنيف يحتوي على منتجات كثيرة
        public ICollection<Product>? Products  { get; set; }
    }
}
