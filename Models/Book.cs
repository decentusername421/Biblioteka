using System.ComponentModel.DataAnnotations;

namespace BibliotekaAPI.Models
{
    public class Book
    {
        public long Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Range(0, 3000)]
        public int Year { get; set; }

        [Required]
        public long AuthorId { get; set; }

        public Author Author { get; set; }

        public List<Copy> Copies { get; set; } = new();
    }
}