using System.ComponentModel.DataAnnotations;

namespace Mission07_Madruga.Models.ViewModels
{
    public class MovieEditViewModel
    {
        public int MovieId { get; set; }

        public int? CategoryId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
        public int? Year { get; set; }

        public string? Director { get; set; }
        public string? Rating { get; set; }

        [Required(ErrorMessage = "Please select whether the movie was edited.")]
        public bool? Edited { get; set; }

        public string? LentTo { get; set; }

        [Required(ErrorMessage = "Please select whether the movie was copied to Plex.")]
        public bool? CopiedToPlex { get; set; }

        public string? Notes { get; set; }
    }
}
