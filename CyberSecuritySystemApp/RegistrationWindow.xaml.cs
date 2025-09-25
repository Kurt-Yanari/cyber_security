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

namespace CyberSecuritySystemApp
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        private CyberSecuritySystem1Entities1 _context = new CyberSecuritySystem1Entities1();
        public RegistrationWindow()
        {
            InitializeComponent();
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            ErrorMessageTextBlock.Text = "";

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorMessageTextBlock.Text = "Логин и пароль не могут быть пустыми.";
                return;
            }

            if (password != confirmPassword)
            {
                ErrorMessageTextBlock.Text = "Пароли не совпадают.";
                return;
            }

            // Проверка, существует ли пользователь с таким логином
            var existingUser = _context.Users.FirstOrDefault(u => u.Username == login);
            if (existingUser != null)
            {
                ErrorMessageTextBlock.Text = "Пользователь с таким логином уже существует.";
                return;
            }

            // Создаем нового пользователя с ролью "User" (RoleID=2)
            User newUser = new User
            {
                Username = login,
                Password = password,
                RoleID = 2 // User
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // После регистрации возвращаемся на окно авторизации
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
