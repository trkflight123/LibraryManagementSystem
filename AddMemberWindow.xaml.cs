using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem
{
    public partial class AddMemberWindow : Window
    {
        public AddMemberWindow()
        {
            InitializeComponent();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fullName = txtFullName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string phone = txtPhone.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    MessageBox.Show("Please enter full name.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Please enter email.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(phone))
                {
                    MessageBox.Show("Please enter phone number.");
                    return;
                }

                string memberType = "Student";
                string status = "Active";

                if (cmbMemberType.SelectedItem is ComboBoxItem typeItem)
                    memberType = typeItem.Content?.ToString() ?? "Student";

                if (cmbStatus.SelectedItem is ComboBoxItem statusItem)
                    status = statusItem.Content?.ToString() ?? "Active";

                using var context = new LibraryDbContext();

                bool emailExists = await context.Members
                    .AnyAsync(m => m.Email.ToLower() == email.ToLower());

                if (emailExists)
                {
                    MessageBox.Show("A member with this email already exists.");
                    return;
                }

                Member member;

                if (memberType == "Student")
                {
                    member = new StudentMember();
                }
                else if (memberType == "Faculty")
                {
                    member = new FacultyMember();
                }
                else
                {
                    member = new GuestMember();
                }

                member.FullName = fullName;
                member.Email = email;
                member.Phone = phone;
                member.Status = status;

                context.Members.Add(member);
                await context.SaveChangesAsync();

                MessageBox.Show("Member added successfully.");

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