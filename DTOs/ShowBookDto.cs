using System.Text.Json.Serialization;
using BibliotekaAPI.Models;

namespace BibliotekaAPI.DTOs
{
    public class ShowBookDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("year")]
        public int Year { get; set; }

        [JsonPropertyName("author")]
        public ShowAuthorDto Author { get; set; }

        public ShowBookDto(Book book)
        {
            Id = book.Id;
            Title = book.Title;
            Year = book.Year;

            if (book.Author != null)
            {
                Author = new ShowAuthorDto(book.Author);
            }
        }
    }
}