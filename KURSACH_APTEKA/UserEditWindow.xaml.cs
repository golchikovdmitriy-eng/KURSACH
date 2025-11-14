using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KURSACH_APTEKA
{
    public partial class UserEditWindow : Window
    {
        private Users user;
        private user128_dbEntities db;

        public UserEditWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
        }

        public UserEditWindow(Users user) : this()
        {
            this.user = user;
            LoadUser();
        }

        private void LoadUser()
        {
            if (user != null)
            {
                txtLogin.Text = user.Login;
                txtFullName.Text = user.FullName;
                cmbRole.SelectedItem = cmbRole.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == user.Role);
                txtPhone.Text = user.Phone;
                txtEmail.Text = user.Email;
                chkIsActive.IsChecked = user.IsActive;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (user == null && string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (user == null)
                {
                    // Проверка на уникальность логина
                    if (db.Users.Any(u => u.Login == txtLogin.Text))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    user = new Users();
                    user.CreatedDate = DateTime.Now;
                    user.Password = txtPassword.Password;
                    db.Users.Add(user);
                }
                else
                {
                    user = db.Users.Find(user.Id);
                    
                    // Проверка на уникальность логина (если изменился)
                    if (user.Login != txtLogin.Text && db.Users.Any(u => u.Login == txtLogin.Text))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Обновление пароля только если введен новый
                    if (!string.IsNullOrWhiteSpace(txtPassword.Password))
                    {
                        user.Password = txtPassword.Password;
                    }
                }

                user.Login = txtLogin.Text;
                user.Role = ((ComboBoxItem)cmbRole.SelectedItem).Content.ToString();
                user.FullName = txtFullName.Text;
                user.Phone = txtPhone.Text;
                user.Email = txtEmail.Text;
                user.IsActive = chkIsActive.IsChecked ?? true;

                db.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            db?.Dispose();
            base.OnClosed(e);
        }
    }
}

