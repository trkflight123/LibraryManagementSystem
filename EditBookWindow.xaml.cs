using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem
{
    public partial class EditBookWindow : Window
    {
        private readonly int bookId;

        public EditBookWindow(int selectedBookId)
        {
            InitializeComponent();

            bookId = selectedBookId;

            Loaded += async (s, e) =>
            {
                await LoadBookDetailsAsync();
            };
        }

        private async System.Threading.Tasks.Task LoadBookDetailsAsync()
        {
            using var context = new LibraryDbContext();

            var book = await context.Books
                .Include(b => b.Authors)
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null)
            {
                MessageBox.Show("Book not found.");
                Close();
                return;
            }

            txtTitle.Text = book.Title;
            txtIsbn.Text = book.Isbn;
            txtAuthors.Text = string.Join(", ", book.Authors.Select(a => a.FullName));
            txtYear.Text = book.Year.ToString();
            txtQuantity.Text = book.Quantity.ToString();
            chkIsReference.IsChecked = book.IsReference;

            cmbStatus.SelectedIndex = book.Status == "Unavailable" ? 1 : 0;
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string title = txtTitle.Text.Trim();
                string isbn = txtIsbn.Text.Trim();
                string authorsText = txtAuthors.Text.Trim();

                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show("Please enter the book title.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(isbn))
                {
                    MessageBox.Show("Please enter the ISBN.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(authorsText))
                {
                    MessageBox.Show("Please enter at least one author.");
                    return;
                }

                if (!int.TryParse(txtYear.Text.Trim(), out int year))
                {
                    MessageBox.Show("Please enter a valid year.");
                    return;
                }

                if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity))
                {
                    MessageBox.Show("Please enter a valid quantity.");
                    return;
                }

                if (quantity < 0)
                {
                    MessageBox.Show("Quantity cannot be negative.");
                    return;
                }

                using var context = new LibraryDbContext();

                var book = await context.Books
                    .Include(b => b.Authors)
                    .FirstOrDefaultAsync(b => b.BookId == bookId);

                if (book == null)
                {
                    MessageBox.Show("Book not found.");
                    return;
                }

                bool isbnExists = await context.Books
                    .AnyAsync(b => b.Isbn == isbn && b.BookId != bookId);

                if (isbnExists)
                {
                    MessageBox.Show("Another book already uses this ISBN.");
                    return;
                }

                string status = "Available";

                if (cmbStatus.SelectedItem is ComboBoxItem selectedItem)
                {
                    status = selectedItem.Content?.ToString() ?? "Available";
                }

                if (quantity == 0)
                {
                    status = "Unavailable";
                }

                var authorNames = authorsText
                    .Split(',')
                    .Select(a => a.Trim())
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Distinct()
                    .ToList();

                List<Author> updatedAuthors = new();

                foreach (string authorName in authorNames)
                {
                    var existingAuthor = await context.Authors
                        .FirstOrDefaultAsync(a => a.FullName.ToLower() == authorName.ToLower());

                    if (existingAuthor != null)
                    {
                        updatedAuthors.Add(existingAuthor);
                    }
                    else
                    {
                        updatedAuthors.Add(new Author
                        {
                            FullName = authorName
                        });
                    }
                }

                book.Title = title;
                book.Isbn = isbn;
                book.Year = year;
                book.Quantity = quantity;
                book.Status = status;
                book.IsReference = chkIsReference.IsChecked == true;

                book.Authors.Clear();

                foreach (var author in updatedAuthors)
                {
                    book.Authors.Add(author);
                }

                await context.SaveChangesAsync();

                MessageBox.Show("Book updated successfully.");

                DialogResult = true;
                Close();
            }
            catch (DbUpdateConcurrencyException)
            {
                MessageBox.Show("This book was updated by another process. Please refresh and try again.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}