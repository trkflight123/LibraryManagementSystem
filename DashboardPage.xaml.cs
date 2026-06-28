using LibraryManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace LibraryManagementSystem.Pages
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await LoadDashboardAsync();
            };
        }

        private async Task LoadDashboardAsync()
        {
            using var context = new LibraryDbContext();

            DateTime today = DateTime.Now.Date;

            int totalBooks = await context.Books.CountAsync();

            int totalMembers = await context.Members.CountAsync();

            int booksBorrowed = await context.Loans
                .CountAsync(l => l.Status == "Borrowed");

            int overdueBooks = await context.Loans
                .CountAsync(l => l.Status == "Borrowed" && l.DueDate.Date < today);

            txtTotalBooks.Text = totalBooks.ToString();
            txtTotalMembers.Text = totalMembers.ToString();
            txtBooksBorrowed.Text = booksBorrowed.ToString();
            txtOverdueBooks.Text = overdueBooks.ToString();

            var recentTransactions = await context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .OrderByDescending(l => l.BorrowedDate)
                .Take(10)
                .ToListAsync();

            RecentTransactionsGrid.ItemsSource = recentTransactions.Select(l => new
            {
                Id = l.LoanId,
                BookTitle = l.Book != null ? l.Book.Title : "",
                MemberName = l.Member != null ? l.Member.FullName : "",
                Type = l.Status == "Returned" ? "Return" : "Borrow",
                Date = l.BorrowedDate.ToString("MMM dd, yyyy"),
                Status = l.Status
            }).ToList();

            var overdueList = await context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .Where(l => l.Status == "Borrowed" && l.DueDate.Date < today)
                .OrderBy(l => l.DueDate)
                .ToListAsync();

            OverdueBooksGrid.ItemsSource = overdueList.Select(l => new
            {
                BookTitle = l.Book != null ? l.Book.Title : "",
                MemberName = l.Member != null ? l.Member.FullName : "",
                DueDate = l.DueDate.ToString("MMM dd, yyyy"),
                DaysOverdue = (today - l.DueDate.Date).Days
            }).ToList();
        }
    }
}