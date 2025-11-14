using System;
using System.Windows;
using KURSACH_APTEKA.Helpers;

namespace KURSACH_APTEKA
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            txtLogin.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AuthHelper.Login(login, password))
            {
                if (AuthHelper.IsAdmin())
                {
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                    this.Close();
                }
                else if (AuthHelper.IsEmployee())
                {
                    EmployeeWindow employeeWindow = new EmployeeWindow();
                    employeeWindow.Show();
                    this.Close();
                }
                else
                {
                    // Если пользователь найден, но роль не определена
                    string role = AuthHelper.CurrentUser?.Role ?? "не определена";
                    string userLogin = AuthHelper.CurrentUser?.Login ?? "не определен";
                    string message = $"Пользователь '{userLogin}' найден, но роль не распознана.\n\n";
                    message += $"Текущая роль в БД: '{role}'\n";
                    message += $"Ожидаются: 'Администратор' или 'Сотрудник'\n\n";
                    message += "Проверьте, что в базе данных роль записана правильно.";
                    MessageBox.Show(message, "Ошибка роли", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPassword.Clear();
                    txtLogin.Focus();
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                txtPassword.Clear();
                txtLogin.Focus();
            }
        }
    }
}

