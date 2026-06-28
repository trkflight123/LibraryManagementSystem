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
    public partial class ReturnsPage : Page
    {
        private List<ReturnLoanViewModel> allLoans = new();

        public ReturnsPage()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await LoadReturnsAsync();
            };
        }

        private async Task LoadReturnsAsync()
        {
            using var context = new LibraryDbContext();

            var loans = await context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .Where(l => l.Status == "Borrowed")
                .OrderByDescending(l => l.BorrowedDate)
                .ToListAsync();

            allLoans = loans.Select(l => new ReturnLoanViewModel
            {
                LoanId = l.LoanId,
                BookTitle = l.Book != null ? l.Book.Title : "",
                MemberName = l.Member != null ? l.Member.FullName : "",
                BorrowedDate = l.BorrowedDate.ToString("MMM dd, yyyy"),
                DueDate = l.DueDate.ToString("MMM dd, yyyy"),
                ReturnDate = "",
                LateFee = 0,
                Status = l.Status
            }).ToList();

            ReturnsGrid.ItemsSource = allLoans;
        }

        private void txtSearchReturn_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearchReturn.Text.ToLower();

            var filtered = allLoans
                .Where(l =>
                    l.BookTitle.ToLower().Contains(keyword) ||
                    l.MemberName.ToLower().Contains(keyword) ||
                    l.Status.ToLower().Contains(keyword))
                .ToList();

            ReturnsGrid.ItemsSource = filtered;
        }

        private async void ReturnBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ReturnsGrid.SelectedItem is not ReturnLoanViewModel selectedLoan)
                {
                    MessageBox.Show("Please select a borrowed book first.");
                    return;
                }

                using var context = new LibraryDbContext();

                var loan = await context.Loans
                    .Include(l => l.Book)
                    .Include(l => l.Member)
                    .FirstOrDefaultAsync(l => l.LoanId == selectedLoan.LoanId);

                if (loan == null)
                {
                    MessageBox.Show("Loan record not found.");
                    return;
                }

                if (loan.Status == "Returned")
                {
                    MessageBox.Show("This book is already returned.");
                    return;
                }

                DateTime returnDate = DateTime.Now;

                int daysLate = Math.Max(0, (returnDate.Date - loan.DueDate.Date).Days);

                decimal lateFee = 0;

                if (loan.Member != null)
                {
                    lateFee = loan.Member.CalculateFee(daysLate);
                }

                loan.ReturnDate = returnDate;
                loan.LateFee = lateFee;
                loan.Status = "Returned";

                if (loan.Book != null)
                {
                    loan.Book.Quantity++;

                    if (loan.Book.Quantity > 0)
                    {
                        loan.Book.Status = "Available";
                    }
                }

                await context.SaveChangesAsync();

                MessageBox.Show($"Book returned successfully.\nLate Fee: ₱{lateFee:0.00}");

                await LoadReturnsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void CalculateFee_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ReturnsGrid.SelectedItem is not ReturnLoanViewModel selectedLoan)
                {
                    MessageBox.Show("Please select a borrowed book first.");
                    return;
                }

                using var context = new LibraryDbContext();

                var loan = await context.Loans
                    .Include(l => l.Member)
                    .FirstOrDefaultAsync(l => l.LoanId == selectedLoan.LoanId);

                if (loan == null)
                {
                    MessageBox.Show("Loan record not found.");
                    return;
                }

                int daysLate = Math.Max(0, (DateTime.Now.Date - loan.DueDate.Date).Days);

                decimal lateFee = 0;

                if (loan.Member != null)
                {
                    lateFee = loan.Member.CalculateFee(daysLate);
                }

                MessageBox.Show(
                    $"Days Late: {daysLate}\nLate Fee: ₱{lateFee:0.00}",
                    "Late Fee Calculation");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

    public class ReturnLoanViewModel
    {
        public int LoanId { get; set; }
        public string BookTitle { get; set; } = "";
        public string MemberName { get; set; } = "";
        public string BorrowedDate { get; set; } = "";
        public string DueDate { get; set; } = "";
        public string ReturnDate { get; set; } = "";
        public decimal LateFee { get; set; }
        public string Status { get; set; } = "";
    }
}