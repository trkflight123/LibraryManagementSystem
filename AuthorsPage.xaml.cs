using LibraryManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem.Pages
{
    public partial class AuthorsPage : Page
    {
        private List<AuthorViewModel> allAuthors = new();

        public AuthorsPage()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await LoadAuthorsAsync();
            };
        }

        private async Task LoadAuthorsAsync()
        {
            using var context = new LibraryDbContext();

            var authors = await context.Authors
                .Include(a => a.Books)
                .OrderBy(a => a.FullName)
                .ToListAsync();

            allAuthors = authors.Select(a => new AuthorViewModel
            {
                AuthorId = a.AuthorId,
                FullName = a.FullName,
                BooksCount = a.Books.Count,
                Remarks = a.Books.Count > 0 ? "Has linked books" : "No books yet"
            }).ToList();

            AuthorsGrid.ItemsSource = allAuthors;
        }

        private void txtSearchAuthor_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearchAuthor.Text.ToLower();

            var filtered = allAuthors
                .Where(a =>
                    a.FullName.ToLower().Contains(keyword) ||
                    a.Remarks.ToLower().Contains(keyword))
                .ToList();

            AuthorsGrid.ItemsSource = filtered;
        }

        private async void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            AddAuthorWindow addAuthorWindow = new AddAuthorWindow();

            bool? result = addAuthorWindow.ShowDialog();

            if (result == true)
            {
                await LoadAuthorsAsync();
            }
        }

        private async void EditAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is not AuthorViewModel selectedAuthor)
            {
                MessageBox.Show("Please select an author first.");
                return;
            }

            EditAuthorWindow editAuthorWindow = new EditAuthorWindow(selectedAuthor.AuthorId);

            bool? result = editAuthorWindow.ShowDialog();

            if (result == true)
            {
                await LoadAuthorsAsync();
            }
        }

        private async void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (AuthorsGrid.SelectedItem is not AuthorViewModel selectedAuthor)
                {
                    MessageBox.Show("Please select an author first.");
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    $"Are you sure you want to delete \"{selectedAuthor.FullName}\"?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                using var context = new LibraryDbContext();

                var author = await context.Authors
                    .Include(a => a.Books)
                    .FirstOrDefaultAsync(a => a.AuthorId == selectedAuthor.AuthorId);

                if (author == null)
                {
                    MessageBox.Show("Author not found.");
                    return;
                }

                if (author.Books.Any())
                {
                    MessageBox.Show(
                        "This author cannot be deleted because there are books linked to this author.\n\nRemove or edit the linked books first.",
                        "Delete Not Allowed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    return;
                }

                context.Authors.Remove(author);
                await context.SaveChangesAsync();

                MessageBox.Show("Author deleted successfully.");

                await LoadAuthorsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }
    }

    public class AuthorViewModel
    {
        public int AuthorId { get; set; }
        public string FullName { get; set; } = "";
        public int BooksCount { get; set; }
        public string Remarks { get; set; } = "";
    }
}