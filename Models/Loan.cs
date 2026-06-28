using System;

namespace LibraryManagementSystem.Models
{
    public class Loan
    {
        public int LoanId { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public int MemberId { get; set; }
        public Member? Member { get; set; }

        public DateTime BorrowedDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; } = "Borrowed";

        public decimal LateFee { get; set; }
    }
}