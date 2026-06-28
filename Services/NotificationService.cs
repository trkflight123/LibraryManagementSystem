using System;

namespace LibraryManagementSystem.Services
{
    public class NotificationService
    {
        public void Subscribe(CheckoutService checkoutService)
        {
            checkoutService.OnBookCheckedOut += ShowNotification;
        }

        private void ShowNotification(object? sender, BookCheckedOutEventArgs e)
        {
            Console.WriteLine($"{e.BookTitle} was checked out by {e.MemberName} on {e.CheckoutDate}.");
        }
    }
}