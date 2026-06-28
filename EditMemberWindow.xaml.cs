using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem
{
    public partial class EditMemberWindow : Window
    {
        private readonly int memberId;

        public EditMemberWindow(int selectedMemberId)
        {
            InitializeComponent();

            memberId = selectedMemberId;

            Loaded += async (s, e) =>
            {
                await LoadMemberAsync();
            };
        }

        private async System.Threading.Tasks.Task LoadMemberAsync()
        {
            using var context = new LibraryDbContext();

            var member = await context.Members
                .FirstOrDefaultAsync(m => m.MemberId == memberId);

            if (member == null)
            {
                MessageBox.Show("Member not found.");
                Close();
                return;
            }

            txtFullName.Text = member.FullName;
            txtEmail.Text = member.Email;
            txtPhone.Text = member.Phone;
            txtMemberType.Text = GetMemberType(member);

            cmbStatus.SelectedIndex = member.Status == "Inactive" ? 1 : 0;
        }

        private string GetMemberType(Member member)
        {
            if (member is StudentMember)
                return "Student";

            if (member is FacultyMember)
                return "Faculty";

            if (member is GuestMember)
                return "Guest";

            return "Unknown";
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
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

                string status = "Active";

                if (cmbStatus.SelectedItem is ComboBoxItem statusItem)
                    status = statusItem.Content?.ToString() ?? "Active";

                using var context = new LibraryDbContext();

                var member = await context.Members
                    .FirstOrDefaultAsync(m => m.MemberId == memberId);

                if (member == null)
                {
                    MessageBox.Show("Member not found.");
                    return;
                }

                bool duplicateEmail = await context.Members
                    .AnyAsync(m => m.Email.ToLower() == email.ToLower() &&
                                   m.MemberId != memberId);

                if (duplicateEmail)
                {
                    MessageBox.Show("Another member already uses this email.");
                    return;
                }

                member.FullName = fullName;
                member.Email = email;
                member.Phone = phone;
                member.Status = status;

                await context.SaveChangesAsync();

                MessageBox.Show("Member updated successfully.");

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