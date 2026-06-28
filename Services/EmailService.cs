using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public class EmailService
    {
        private readonly string senderEmail = "trkflight69@gmail.com";
        private readonly string appPassword = "jclk nomt uwhn emuk";

        public async Task SendCheckoutEmailAsync(
            string recipientEmail,
            string bookTitle,
            DateTime borrowedDate,
            DateTime dueDate)
        {
            using MailMessage mail = new MailMessage();

            mail.From = new MailAddress(senderEmail, "Library Management System");
            mail.To.Add(recipientEmail);
            mail.Subject = "Book Checkout Confirmation";

            mail.Body =
                $"Good day!\n\n" +
                $"You have successfully checked out the book:\n\n" +
                $"Book Title: {bookTitle}\n" +
                $"Date Borrowed: {borrowedDate:MMMM dd, yyyy}\n" +
                $"Due Date: {dueDate:MMMM dd, yyyy}\n\n" +
                $"Please return the book on or before the due date to avoid late fees.\n\n" +
                $"Thank you,\n" +
                $"Library Management System";

            using SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);

            smtp.Credentials = new NetworkCredential(senderEmail, appPassword);
            smtp.EnableSsl = true;

            await smtp.SendMailAsync(mail);
        }
    }
}