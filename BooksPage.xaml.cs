using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem.Pages
{
    public partial class BooksPage : Page
    {
        private List<BookViewModel> allBooks = new();

        public BooksPage()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await LoadBooksAsync();
            };
        }

        private async Task LoadBooksAsync()
        {
            using var context = new LibraryDbContext();

            var books = await context.Books
                .Include(b => b.Authors)
                .OrderBy(b => b.BookId)
                .ToListAsync();

            allBooks = books.Select(b => new BookViewModel
            {
                BookId = b.BookId,
                Title = b.Title,
                Isbn = b.Isbn,
                Authors = string.Join(", ", b.Authors.Select(a => a.FullName)),
                Year = b.Year,
                Quantity = b.Quantity,
                Status = b.Status
            }).ToList();

            BooksGrid.ItemsSource = allBooks;
        }

        private void txtSearchBook_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearchBook.Text.ToLower();

            var filteredBooks = allBooks
                .Where(b =>
                    b.Title.ToLower().Contains(keyword) ||
                    b.Isbn.ToLower().Contains(keyword) ||
                    b.Authors.ToLower().Contains(keyword) ||
                    b.Status.ToLower().Contains(keyword))
                .ToList();

            BooksGrid.ItemsSource = filteredBooks;
        }

        private async void AddBook_Click(object sender, RoutedEventArgs e)
        {
            AddBookWindow addBookWindow = new AddBookWindow();

            bool? result = addBookWindow.ShowDialog();

            if (result == true)
            {
                await LoadBooksAsync();
            }
        }

        private async void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is not BookViewModel selectedBook)
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            EditBookWindow editBookWindow = new EditBookWindow(selectedBook.BookId);

            bool? result = editBookWindow.ShowDialog();

            if (result == true)
            {
                await LoadBooksAsync();
            }
        }

        private async void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BooksGrid.SelectedItem is not BookViewModel selectedBook)
                {
                    MessageBox.Show("Please select a book first.");
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    $"Are you sure you want to delete {selectedBook.Title}?",
                    "Delete Book",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                using var context = new LibraryDbContext();

                var book = await context.Books
                    .Include(b => b.Authors)
                    .FirstOrDefaultAsync(b => b.BookId == selectedBook.BookId);

                if (book == null)
                {
                    MessageBox.Show("Book not found.");
                    return;
                }

                context.Books.Remove(book);
                await context.SaveChangesAsync();

                MessageBox.Show("Book deleted successfully.");

                await LoadBooksAsync();
            }
            catch
            {
                MessageBox.Show("This book cannot be deleted because it may already have loan records.");
            }
        }
    }

    public class BookViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; } = "";
        public string Isbn { get; set; } = "";
        public string Authors { get; set; } = "";
        public int Year { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; } = "";
    }
}