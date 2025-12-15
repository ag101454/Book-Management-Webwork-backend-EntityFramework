using System.ComponentModel.DataAnnotations;

namespace Entity_Framework_Practice_1.Models
{
    public class Book
    {
        [Required]
        public int BookId { get; set; }

        [Required]
        public string? BookTitle { get; set; }
    }
}
