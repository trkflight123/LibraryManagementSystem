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
    public partial class AddBookWindow : Window
    {
        public AddBookWindow()
        {
            InitializeComponent();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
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

                bool isbnExists = await context.Books
                    .AnyAsync(b => b.Isbn == isbn);

                if (isbnExists)
                {
                    MessageBox.Show("A book with this ISBN already exists.");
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

                List<Author> authors = new();

                foreach (string authorName in authorNames)
                {
                    var existingAuthor = await context.Authors
                        .FirstOrDefaultAsync(a => a.FullName.ToLower() == authorName.ToLower());

                    if (existingAuthor != null)
                    {
                        authors.Add(existingAuthor);
                    }
                    else
                    {
                        authors.Add(new Author
                        {
                            FullName = authorName
                        });
                    }
                }

                var book = new Book
                {
                    Title = title,
                    Isbn = isbn,
                    Year = year,
                    Quantity = quantity,
                    Status = status,
                    IsReference = chkIsReference.IsChecked == true,
                    Authors = authors
                };

                context.Books.Add(book);
                await context.SaveChangesAsync();

                MessageBox.Show("Book added successfully.");

                DialogResult = true;
                Close();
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