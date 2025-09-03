using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = "";

        [Required, StringLength(150)]
        public string Author { get; set; } = "";

        [StringLength(80)]
        public string? Genre { get; set; }

        [StringLength(500)]
        public string? Summary { get; set; }

        public bool IsCheckedOut { get; set; }

        [StringLength(120)]
        public string? Borrower { get; set; }
        public DateTime? DueDate { get; set; }

        [StringLength(250)]
        public string? Tags { get; set; }

        public string Status => IsCheckedOut ? "Checked out" : "Available";
    }
}
