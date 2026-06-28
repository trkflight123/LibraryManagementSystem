using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public class BookCheckedOutEventArgs : EventArgs
    {
        public string BookTitle { get; set; } = "";
        public string MemberName { get; set; } = "";
        public DateTime CheckoutDate { get; set; }
    }

    public class CheckoutService
    {
        private readonly LibraryDbContext _context;
        private readonly EmailService _emailService;

        private static readonly SemaphoreSlim _checkoutLock = new SemaphoreSlim(1, 1);

        public event EventHandler<BookCheckedOutEventArgs>? OnBookCheckedOut;

        public CheckoutService(LibraryDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // This is the exact method required in your exam instruction.
        public async Task CheckoutBookAsync(int bookId)
        {
            int defaultMemberId = 1;
            await CheckoutBookAsync(bookId, defaultMemberId);
        }

        public async Task CheckoutBookAsync(int bookId, int memberId)
        {
            await _checkoutLock.WaitAsync();

            try
            {
                var book = await _context.Books
                    .FirstOrDefaultAsync(b => b.BookId == bookId);

                var member = await _context.Members
                    .FirstOrDefaultAsync(m => m.MemberId == memberId);

                if (book == null)
                    throw new Exception("Book not found.");

                if (member == null)
                    throw new Exception("Member not found.");

                if (book.Quantity <= 0)
                    throw new Exception("This book is no longer available.");

                book.Quantity--;

                if (book.Quantity == 0)
                {
                    book.Status = "Unavailable";
                }

                DateTime borrowedDate = DateTime.Now;
                DateTime dueDate = borrowedDate.AddDays(3);

                var loan = new Loan
                {
                    BookId = book.BookId,
                    MemberId = member.MemberId,
                    BorrowedDate = borrowedDate,
                    DueDate = dueDate,
                    Status = "Borrowed"
                };

                _context.Loans.Add(loan);

                await _context.SaveChangesAsync();

                await LogTransactionAsync(book.Title, member.FullName);

                OnBookCheckedOut?.Invoke(this, new BookCheckedOutEventArgs
                {
                    BookTitle = book.Title,
                    MemberName = member.FullName,
                    CheckoutDate = borrowedDate
                });

                _ = Task.Run(async () =>
                {
                    await _emailService.SendCheckoutEmailAsync(
                        member.Email,
                        book.Title,
                        loan.BorrowedDate,
                        loan.DueDate);
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new Exception("Another librarian already updated this book. Please refresh and try again.");
            }
            finally
            {
                _checkoutLock.Release();
            }
        }

        private async Task LogTransactionAsync(string bookTitle, string memberName)
        {
            string folderPath = "Logs";
            string filePath = Path.Combine(folderPath, "checkout-log.txt");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string logMessage =
                $"{DateTime.Now:yyyy-MM-dd hh:mm:ss tt} - {memberName} checked out {bookTitle}{Environment.NewLine}";

            await File.AppendAllTextAsync(filePath, logMessage);
        }
    }
}