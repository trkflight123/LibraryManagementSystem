using System.Windows;
using LibraryManagementSystem.Pages;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DatabaseSeeder.Initialize();

            MainFrame.Navigate(new DashboardPage());
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DashboardPage());
        }

        private void Books_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BooksPage());
        }

        private void Authors_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AuthorsPage());
        }

        private void Members_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MembersPage());
        }

        private void Loans_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoansPage());
        }

        private void Returns_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ReturnsPage());
        }

        private void Signout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to sign out?",
                "Sign Out",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();

                // Or if you have LoginWindow:
                // LoginWindow login = new LoginWindow();
                // login.Show();
                // this.Close();
            }
        }
    }
}