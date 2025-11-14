using System;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace KURSACH_APTEKA.Helpers
{
    public static class AuthHelper
    {
        public static Users CurrentUser { get; set; }

        public static bool Login(string login, string password)
        {
            try
            {
                using (var db = new user128_dbEntities())
                {
                    // Сначала проверяем, существует ли пользователь с таким логином
                    var user = db.Users.FirstOrDefault(u => u.Login == login);
                    
                    if (user == null)
                    {
                        // Пользователь не найден
                        return false;
                    }
                    
                    // Проверяем пароль
                    if (user.Password != password)
                    {
                        // Неверный пароль
                        return false;
                    }
                    
                    // Проверяем, активен ли пользователь
                    if (!user.IsActive)
                    {
                        MessageBox.Show("Ваш аккаунт деактивирован. Обратитесь к администратору.", 
                            "Аккаунт неактивен", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }
                    
                    // Все проверки пройдены
                    CurrentUser = user;
                    user.LastLoginDate = DateTime.Now;
                    db.SaveChanges();
                    return true;
                }
            }
            catch (System.Data.SqlClient.SqlException sqlEx)
            {
                string errorMessage = "Ошибка подключения к базе данных.\n\n";
                errorMessage += $"Код ошибки: {sqlEx.Number}\n";
                errorMessage += $"Сообщение: {sqlEx.Message}\n\n";
                errorMessage += "Возможные причины:\n";
                errorMessage += "1. База данных не создана\n";
                errorMessage += "2. SQL Server не запущен\n";
                errorMessage += "3. Неправильное имя сервера в строке подключения\n\n";
                errorMessage += "Проверьте файл App.config и убедитесь, что:\n";
                errorMessage += "- База данных KURSACH_APTEKA_DB создана\n";
                errorMessage += "- Имя сервера указано правильно\n";
                errorMessage += "- SQL Server запущен";
                
                MessageBox.Show(errorMessage, "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка при входе: {ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMessage += $"Внутренняя ошибка: {ex.InnerException.Message}";
                }
                MessageBox.Show(errorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
            return false;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool IsAdmin()
        {
            if (CurrentUser == null) return false;
            string role = CurrentUser.Role?.Trim() ?? "";
            return role.Equals("Администратор", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsEmployee()
        {
            if (CurrentUser == null) return false;
            string role = CurrentUser.Role?.Trim() ?? "";
            return role.Equals("Сотрудник", StringComparison.OrdinalIgnoreCase);
        }
    }
}

