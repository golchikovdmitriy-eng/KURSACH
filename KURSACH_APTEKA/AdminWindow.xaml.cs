using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using KURSACH_APTEKA.Helpers;

namespace KURSACH_APTEKA
{
    public partial class AdminWindow : Window
    {
        private user128_dbEntities db;

        public AdminWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
            txtCurrentUser.Text = AuthHelper.CurrentUser?.FullName ?? "";
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загрузка товаров
                dgProducts.ItemsSource = db.Products.Include("Categories").Include("Suppliers").ToList();
                
                // Загрузка категорий
                dgCategories.ItemsSource = db.Categories.ToList();
                
                // Загрузка поставщиков
                dgSuppliers.ItemsSource = db.Suppliers.ToList();
                
                // Загрузка клиентов
                dgCustomers.ItemsSource = db.Customers.ToList();
                
                // Загрузка заказов
                dgOrders.ItemsSource = db.Orders.Include("Customers").Include("Users").ToList();
                
                // Загрузка пользователей
                dgUsers.ItemsSource = db.Users.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            AuthHelper.Logout();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        // Товары
        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            ProductEditWindow window = new ProductEditWindow();
            if (window.ShowDialog() == true)
            {
                BtnRefreshProducts_Click(sender, e);
            }
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Products product)
            {
                ProductEditWindow window = new ProductEditWindow(product);
                if (window.ShowDialog() == true)
                {
                    BtnRefreshProducts_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Products product)
            {
                if (MessageBox.Show($"Удалить товар '{product.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.Products.Remove(product);
                        db.SaveChanges();
                        BtnRefreshProducts_Click(sender, e);
                        MessageBox.Show("Товар удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshProducts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (db != null)
                {
                    db.Dispose();
                }
                db = new user128_dbEntities();
                dgProducts.ItemsSource = db.Products.Include("Categories").Include("Suppliers").ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Категории
        private void BtnAddCategory_Click(object sender, RoutedEventArgs e)
        {
            CategoryEditWindow window = new CategoryEditWindow();
            if (window.ShowDialog() == true)
            {
                BtnRefreshCategories_Click(sender, e);
            }
        }

        private void BtnEditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (dgCategories.SelectedItem is Categories category)
            {
                CategoryEditWindow window = new CategoryEditWindow(category);
                if (window.ShowDialog() == true)
                {
                    BtnRefreshCategories_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show("Выберите категорию для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (dgCategories.SelectedItem is Categories category)
            {
                if (MessageBox.Show($"Удалить категорию '{category.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.Categories.Remove(category);
                        db.SaveChanges();
                        BtnRefreshCategories_Click(sender, e);
                        MessageBox.Show("Категория удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите категорию для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshCategories_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (db != null)
                {
                    db.Dispose();
                }
                db = new user128_dbEntities();
                dgCategories.ItemsSource = db.Categories.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Поставщики
        private void BtnAddSupplier_Click(object sender, RoutedEventArgs e)
        {
            SupplierEditWindow window = new SupplierEditWindow();
            if (window.ShowDialog() == true)
            {
                BtnRefreshSuppliers_Click(sender, e);
            }
        }

        private void BtnEditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Suppliers supplier)
            {
                SupplierEditWindow window = new SupplierEditWindow(supplier);
                if (window.ShowDialog() == true)
                {
                    BtnRefreshSuppliers_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Suppliers supplier)
            {
                if (MessageBox.Show($"Удалить поставщика '{supplier.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.Suppliers.Remove(supplier);
                        db.SaveChanges();
                        BtnRefreshSuppliers_Click(sender, e);
                        MessageBox.Show("Поставщик удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshSuppliers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (db != null)
                {
                    db.Dispose();
                }
                db = new user128_dbEntities();
                dgSuppliers.ItemsSource = db.Suppliers.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Клиенты
        private void BtnAddCustomer_Click(object sender, RoutedEventArgs e)
        {
            CustomerEditWindow window = new CustomerEditWindow();
            if (window.ShowDialog() == true)
            {
                BtnRefreshCustomers_Click(sender, e);
            }
        }

        private void BtnEditCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customers customer)
            {
                CustomerEditWindow window = new CustomerEditWindow(customer);
                if (window.ShowDialog() == true)
                {
                    BtnRefreshCustomers_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customers customer)
            {
                if (MessageBox.Show($"Удалить клиента '{customer.FullName}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.Customers.Remove(customer);
                        db.SaveChanges();
                        BtnRefreshCustomers_Click(sender, e);
                        MessageBox.Show("Клиент удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshCustomers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (db != null)
                {
                    db.Dispose();
                }
                db = new user128_dbEntities();
                dgCustomers.ItemsSource = db.Customers.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Заказы
        private void BtnViewOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders order)
            {
                OrderViewWindow window = new OrderViewWindow(order);
                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заказ для просмотра", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (db != null)
                {
                    db.Dispose();
                }
                db = new user128_dbEntities();
                dgOrders.ItemsSource = db.Orders.Include("Customers").Include("Users").ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Пользователи
        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            UserEditWindow window = new UserEditWindow();
            if (window.ShowDialog() == true)
            {
                BtnRefreshUsers_Click(sender, e);
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is Users user)
            {
                UserEditWindow window = new UserEditWindow(user);
                if (window.ShowDialog() == true)
                {
                    BtnRefreshUsers_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is Users user)
            {
                if (user.Id == AuthHelper.CurrentUser.Id)
                {
                    MessageBox.Show("Нельзя удалить текущего пользователя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (MessageBox.Show($"Удалить пользователя '{user.Login}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.Users.Remove(user);
                        db.SaveChanges();
                        BtnRefreshUsers_Click(sender, e);
                        MessageBox.Show("Пользователь удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (db != null)
                {
                    db.Dispose();
                }
                db = new user128_dbEntities();
                dgUsers.ItemsSource = db.Users.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            db?.Dispose();
            base.OnClosed(e);
        }
    }
}

