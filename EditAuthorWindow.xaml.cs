using LibraryManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;

namespace LibraryManagementSystem
{
    public partial class EditAuthorWindow : Window
    {
        private readonly int authorId;

        public EditAuthorWindow(int selectedAuthorId)
        {
            InitializeComponent();

            authorId = selectedAuthorId;

            Loaded += async (s, e) =>
            {
                await LoadAuthorAsync();
            };
        }

        private async System.Threading.Tasks.Task LoadAuthorAsync()
        {
            using var context = new LibraryDbContext();

            var author = await context.Authors
                .FirstOrDefaultAsync(a => a.AuthorId == authorId);

            if (author == null)
            {
                MessageBox.Show("Author not found.");
                Close();
                return;
            }

            txtFullName.Text = author.FullName;
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fullName = txtFullName.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    MessageBox.Show("Please enter the author's full name.");
                    return;
                }

                using var context = new LibraryDbContext();

                var author = await context.Authors
                    .FirstOrDefaultAsync(a => a.AuthorId == authorId);

                if (author == null)
                {
                    MessageBox.Show("Author not found.");
                    return;
                }

                bool duplicateExists = await context.Authors
                    .AnyAsync(a => a.FullName.ToLower() == fullName.ToLower() &&
                                   a.AuthorId != authorId);

                if (duplicateExists)
                {
                    MessageBox.Show("Another author already has this name.");
                    return;
                }

                author.FullName = fullName;

                await context.SaveChangesAsync();

                MessageBox.Show("Author updated successfully.");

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