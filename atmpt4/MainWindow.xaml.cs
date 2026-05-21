using atmpt4.Helpers;
using atmpt4.Interfaces;
using atmpt4.Models;
using atmpt4.Pages;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace atmpt4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static User? User { get; set; }
        public IPagable CurrentPage { get; set; }
        public MainWindow(User? user)
        {
            User = user;
            CurrentPage = new ProductsPage();
            InitializeComponent();

            FrameContext.MainWindowFrame = MainFrame;
            FrameContext.MainWindowFrame.Navigate(CurrentPage);
            TitleBlock.Text = CurrentPage.PageTitle;

            SetData();
        }

        private void SetData()
        {
            if (User != null)
            {
                UserDataBlock.Text = $"{User.Surname} {User.Name} {User.Patronymic} ({User.Role.Name})";
            }
            else
            {
                UserDataBlock.Text = "Гость";
            }
        }

        private void OnExit(object sender, RoutedEventArgs e)
        {
            User = null;
            new LoginWindow().Show();
            Close();
        }
    }
}