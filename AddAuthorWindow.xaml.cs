using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;

namespace LibraryManagementSystem
{
    public partial class AddAuthorWindow : Window
    {
        public AddAuthorWindow()
        {
            InitializeComponent();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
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

                bool authorExists = await context.Authors
                    .AnyAsync(a => a.FullName.ToLower() == fullName.ToLower());

                if (authorExists)
                {
                    MessageBox.Show("This author already exists.");
                    return;
                }

                var author = new Author
                {
                    FullName = fullName
                };

                context.Authors.Add(author);
                await context.SaveChangesAsync();

                MessageBox.Show("Author added successfully.");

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