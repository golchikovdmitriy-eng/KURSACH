using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using KURSACH_APTEKA.Helpers;

namespace KURSACH_APTEKA
{
    public partial class CartWindow : Window
    {
        private List<CartItem> cartItems;
        private EmployeeWindow parentWindow;
        private user128_dbEntities db;

        public CartWindow(List<CartItem> cartItems, EmployeeWindow parentWindow)
        {
            InitializeComponent();
            this.cartItems = cartItems;
            this.parentWindow = parentWindow;
            db = new user128_dbEntities();
            LoadCart();
        }

        private void LoadCart()
        {
            foreach (var item in cartItems)
            {
                item.Subtotal = item.Product.Price * item.Quantity;
            }
            dgCartItems.ItemsSource = cartItems.ToList();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = cartItems.Sum(item => item.Subtotal);
            txtTotal.Text = total.ToString("N2") + " ₽";
        }

        private void BtnIncrease_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CartItem item)
            {
                if (item.Quantity < item.Product.Quantity)
                {
                    item.Quantity++;
                    item.Subtotal = item.Product.Price * item.Quantity;
                    LoadCart();
                }
                else
                {
                    MessageBox.Show("Недостаточно товара на складе", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CartItem item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                    item.Subtotal = item.Product.Price * item.Quantity;
                    LoadCart();
                }
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CartItem item)
            {
                if (MessageBox.Show($"Удалить '{item.Product.Name}' из корзины?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    cartItems.Remove(item);
                    LoadCart();
                }
            }
        }

        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreateOrderWindow createOrderWindow = new CreateOrderWindow(cartItems, this);
            if (createOrderWindow.ShowDialog() == true)
            {
                DialogResult = true;
                Close();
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


