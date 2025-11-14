using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using KURSACH_APTEKA.Helpers;

namespace KURSACH_APTEKA
{
    public partial class EmployeeWindow : Window
    {
        private user128_dbEntities db;
        private List<Products> allProducts;
        private List<CartItem> cartItems;

        public EmployeeWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
            cartItems = new List<CartItem>();
            txtEmployeeName.Text = AuthHelper.CurrentUser?.FullName ?? "";
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                allProducts = db.Products.Include("Categories").Include("Suppliers")
                    .Where(p => p.IsActive)
                    .ToList();

                itemsProducts.ItemsSource = allProducts;
                UpdateStatistics();

                // Загрузка категорий для фильтра
                var categories = db.Categories.ToList();
                cmbCategoryFilter.ItemsSource = categories;
                cmbCategoryFilter.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            txtTotalProducts.Text = allProducts?.Count.ToString() ?? "0";
            txtInStock.Text = allProducts?.Where(p => p.Quantity > 0).Count().ToString() ?? "0";
            txtInCart.Text = cartItems.Sum(item => item.Quantity).ToString();
            txtTotalAmount.Text = cartItems.Sum(item => item.Product.Price * item.Quantity).ToString("N2") + " ₽";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPlaceholder != null)
            {
                txtPlaceholder.Visibility = string.IsNullOrWhiteSpace(txtSearch.Text) ? Visibility.Visible : Visibility.Collapsed;
            }
            FilterProducts();
        }

        private void CmbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterProducts();
        }

        private void FilterProducts()
        {
            try
            {
                var filtered = allProducts.AsQueryable();

                // Фильтр по поиску
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string searchText = txtSearch.Text.ToLower();
                    filtered = filtered.Where(p => 
                        p.Name.ToLower().Contains(searchText) ||
                        (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
                        (p.Manufacturer != null && p.Manufacturer.ToLower().Contains(searchText)));
                }

                // Фильтр по категории
                if (cmbCategoryFilter.SelectedItem is Categories selectedCategory)
                {
                    filtered = filtered.Where(p => p.CategoryId == selectedCategory.Id);
                }

                itemsProducts.ItemsSource = filtered.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProductCard_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new SolidColorBrush(Color.FromArgb(255, 245, 245, 245));
                border.BorderBrush = new SolidColorBrush(Color.FromArgb(255, 76, 175, 80));
                border.BorderThickness = new Thickness(2);
            }
        }

        private void ProductCard_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = Brushes.White;
                border.BorderBrush = new SolidColorBrush(Color.FromArgb(255, 224, 224, 224));
                border.BorderThickness = new Thickness(1);
            }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Products product)
            {
                var existingItem = cartItems.FirstOrDefault(item => item.Product.Id == product.Id);
                if (existingItem != null)
                {
                    if (existingItem.Quantity < product.Quantity)
                    {
                        existingItem.Quantity++;
                    }
                    else
                    {
                        MessageBox.Show("Недостаточно товара на складе", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else
                {
                    if (product.Quantity > 0)
                    {
                        cartItems.Add(new CartItem { Product = product, Quantity = 1 });
                    }
                    else
                    {
                        MessageBox.Show("Товар отсутствует на складе", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                UpdateStatistics();
                MessageBox.Show($"Товар '{product.Name}' добавлен в корзину", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            CartWindow cartWindow = new CartWindow(cartItems, this);
            if (cartWindow.ShowDialog() == true)
            {
                cartItems.Clear();
                UpdateStatistics();
            }
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.ShowDialog();
        }

        private void BtnCustomers_Click(object sender, RoutedEventArgs e)
        {
            CustomersWindow customersWindow = new CustomersWindow();
            customersWindow.ShowDialog();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            AuthHelper.Logout();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            db?.Dispose();
            base.OnClosed(e);
        }
    }

    public class CartItem
    {
        public Products Product { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }
}

