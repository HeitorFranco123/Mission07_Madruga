using System.ComponentModel.DataAnnotations;

namespace Mission07_Madruga.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation
        public List<Movie> Movies { get; set; } = new();
    }
}
