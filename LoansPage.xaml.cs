using LibraryManagementSystem.Data;
using LibraryManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem.Pages
{
    public partial class LoansPage : Page
    {
        public LoansPage()
        {
            InitializeComponent();

            // Due date is automatically 3 days after today
            dpDueDate.SelectedDate = DateTime.Now.AddDays(3);
            dpDueDate.IsEnabled = false;

            Loaded += async (s, e) =>
            {
                await LoadPageDataAsync();
            };
        }

        private async Task LoadPageDataAsync()
        {
            using var context = new LibraryDbContext();

            var books = await context.Books
                .Where(b => b.Quantity > 0)
                .ToListAsync();

            var members = await context.Members
                .Where(m => m.Status == "Active")
                .ToListAsync();

            var loans = await context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .OrderByDescending(l => l.BorrowedDate)
                .ToListAsync();

            cmbBooks.ItemsSource = books;
            cmbMembers.ItemsSource = members;

            LoansGrid.ItemsSource = loans.Select(l => new
            {
                l.LoanId,
                BookTitle = l.Book != null ? l.Book.Title : "",
                MemberName = l.Member != null ? l.Member.FullName : "",
                BorrowedDate = l.BorrowedDate.ToString("MMM dd, yyyy"),
                DueDate = l.DueDate.ToString("MMM dd, yyyy"),
                l.Status
            }).ToList();

            // Refresh displayed due date
            dpDueDate.SelectedDate = DateTime.Now.AddDays(3);
        }

        private async void CheckOutBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbBooks.SelectedValue == null)
                {
                    MessageBox.Show("Please select a book.");
                    return;
                }

                if (cmbMembers.SelectedValue == null)
                {
                    MessageBox.Show("Please select a member.");
                    return;
                }

                int bookId = (int)cmbBooks.SelectedValue;
                int memberId = (int)cmbMembers.SelectedValue;

                using var context = new LibraryDbContext();

                var emailService = new EmailService();
                var checkoutService = new CheckoutService(context, emailService);

                var notificationService = new NotificationService();
                notificationService.Subscribe(checkoutService);

                // Due date is handled inside CheckoutService:
                // borrowedDate = DateTime.Now
                // dueDate = borrowedDate.AddDays(3)
                await checkoutService.CheckoutBookAsync(bookId, memberId);

                MessageBox.Show("Book checked out successfully.");

                await LoadPageDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}