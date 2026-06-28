using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem.Pages
{
    public partial class MembersPage : Page
    {
        private List<MemberViewModel> allMembers = new();

        public MembersPage()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await LoadMembersAsync();
            };
        }

        private async Task LoadMembersAsync()
        {
            using var context = new LibraryDbContext();

            var members = await context.Members
                .OrderBy(m => m.FullName)
                .ToListAsync();

            allMembers = members.Select(m => new MemberViewModel
            {
                MemberId = m.MemberId,
                FullName = m.FullName,
                Email = m.Email,
                Phone = m.Phone,
                Status = m.Status,
                MemberType = GetMemberType(m)
            }).ToList();

            MembersGrid.ItemsSource = allMembers;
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

        private void txtSearchMember_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearchMember.Text.ToLower();

            var filtered = allMembers
                .Where(m =>
                    m.FullName.ToLower().Contains(keyword) ||
                    m.Email.ToLower().Contains(keyword) ||
                    m.Phone.ToLower().Contains(keyword) ||
                    m.MemberType.ToLower().Contains(keyword) ||
                    m.Status.ToLower().Contains(keyword))
                .ToList();

            MembersGrid.ItemsSource = filtered;
        }

        private async void AddMember_Click(object sender, RoutedEventArgs e)
        {
            AddMemberWindow addMemberWindow = new AddMemberWindow();

            bool? result = addMemberWindow.ShowDialog();

            if (result == true)
            {
                await LoadMembersAsync();
            }
        }

        private async void EditMember_Click(object sender, RoutedEventArgs e)
        {
            if (MembersGrid.SelectedItem is not MemberViewModel selectedMember)
            {
                MessageBox.Show("Please select a member first.");
                return;
            }

            EditMemberWindow editMemberWindow = new EditMemberWindow(selectedMember.MemberId);

            bool? result = editMemberWindow.ShowDialog();

            if (result == true)
            {
                await LoadMembersAsync();
            }
        }

        private async void DeleteMember_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MembersGrid.SelectedItem is not MemberViewModel selectedMember)
                {
                    MessageBox.Show("Please select a member first.");
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    $"Are you sure you want to delete \"{selectedMember.FullName}\"?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                using var context = new LibraryDbContext();

                bool hasLoanRecords = await context.Loans
                    .AnyAsync(l => l.MemberId == selectedMember.MemberId);

                if (hasLoanRecords)
                {
                    MessageBox.Show(
                        "This member cannot be deleted because they already have loan records.\n\nYou can edit the status to Inactive instead.",
                        "Delete Not Allowed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    return;
                }

                var member = await context.Members
                    .FirstOrDefaultAsync(m => m.MemberId == selectedMember.MemberId);

                if (member == null)
                {
                    MessageBox.Show("Member not found.");
                    return;
                }

                context.Members.Remove(member);
                await context.SaveChangesAsync();

                MessageBox.Show("Member deleted successfully.");

                await LoadMembersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }
    }

    public class MemberViewModel
    {
        public int MemberId { get; set; }
        public string FullName { get; set; } = "";
        public string MemberType { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Status { get; set; } = "";
    }
}