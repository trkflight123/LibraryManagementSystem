using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Data
{
    public static class DatabaseSeeder
    {
        public static void Initialize()
        {
            using var context = new LibraryDbContext();

            context.Database.EnsureCreated();

            if (!context.Authors.Any())
            {
                var rizal = new Author
                {
                    FullName = "Jose Rizal"
                };

                var balagtas = new Author
                {
                    FullName = "Francisco Balagtas"
                };

                var book1 = new Book
                {
                    Title = "Noli Me Tangere",
                    Isbn = "978-971-001-001",
                    Year = 1887,
                    Quantity = 5,
                    Status = "Available",
                    IsReference = false,
                    Authors = new List<Author> { rizal }
                };

                var book2 = new Book
                {
                    Title = "El Filibusterismo",
                    Isbn = "978-971-001-002",
                    Year = 1891,
                    Quantity = 3,
                    Status = "Available",
                    IsReference = false,
                    Authors = new List<Author> { rizal }
                };

                var book3 = new Book
                {
                    Title = "Florante at Laura",
                    Isbn = "978-971-001-003",
                    Year = 1838,
                    Quantity = 2,
                    Status = "Available",
                    IsReference = false,
                    Authors = new List<Author> { balagtas }
                };

                context.Books.AddRange(book1, book2, book3);
            }

            if (!context.Members.Any())
            {
                context.Members.AddRange(
                    new StudentMember
                    {
                        FullName = "Juan Dela Cruz",
                        Email = "juan@example.com",
                        Phone = "09123456789",
                        Status = "Active"
                    },
                    new FacultyMember
                    {
                        FullName = "Maria Santos",
                        Email = "maria@example.com",
                        Phone = "09987654321",
                        Status = "Active"
                    },
                    new GuestMember
                    {
                        FullName = "Pedro Reyes",
                        Email = "pedro@example.com",
                        Phone = "09111222333",
                        Status = "Active"
                    }
                );
            }

            context.SaveChanges();
        }
    }
}