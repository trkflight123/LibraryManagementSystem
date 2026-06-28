using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int BookId { get; set; }

        public string Title { get; set; } = "";

        public string Isbn { get; set; } = "";

        public int Year { get; set; }

        public int Quantity { get; set; }

        public string Status { get; set; } = "Available";

        public bool IsReference { get; set; }

        public List<Author> Authors { get; set; } = new();

        // For SQLite concurrency checking
        public int RowVersion { get; set; } = 1;

        public bool IsAvailable => Quantity > 0 && Status == "Available";
    }
}