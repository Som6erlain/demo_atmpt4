using atmpt4.Helpers;
using atmpt4.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace atmpt4
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void OnAuth(object sender, RoutedEventArgs e)
        {
            if (LoginBox.Text == "" && PasswordBox.Password == "")
            {
                ErrorBlock.Visibility = Visibility.Visible;
                ErrorBlock.Text = "Поля обязательны для заполнения";
            }
            else
            {
                User? user = DbControl.AuthorizeUser(LoginBox.Text, PasswordBox.Password);

                if (user != null)
                {
                    new MainWindow(user).Show();
                    Close();
                }
                else
                {
                    ErrorBlock.Visibility = Visibility.Visible;
                    ErrorBlock.Text = "Неверный логин или пароль";
                    PasswordBox.Password = "";
                }
            }
        }

        private void OnGuest(object sender, RoutedEventArgs e)
        {
            new MainWindow(null).Show();
            Close();
        }
    }
}
