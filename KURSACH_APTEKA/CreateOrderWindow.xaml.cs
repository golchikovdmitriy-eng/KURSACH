using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using KURSACH_APTEKA.Helpers;

namespace KURSACH_APTEKA
{
    public partial class CreateOrderWindow : Window
    {
        private List<CartItem> cartItems;
        private CartWindow parentWindow;
        private user128_dbEntities db;
        private Customers selectedCustomer;

        public CreateOrderWindow(List<CartItem> cartItems, CartWindow parentWindow)
        {
            InitializeComponent();
            this.cartItems = cartItems;
            this.parentWindow = parentWindow;
            db = new user128_dbEntities();
            LoadData();
        }

        private void LoadData()
        {
            cmbCustomer.ItemsSource = db.Customers.ToList();
            decimal total = cartItems.Sum(item => item.Subtotal);
            txtTotal.Text = total.ToString("N2") + " ₽";
        }

        private void CmbCustomer_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbCustomer.SelectedItem is Customers customer)
            {
                selectedCustomer = customer;
                txtDeliveryAddress.Text = customer.Address ?? "";
            }
        }

        private void BtnNewCustomer_Click(object sender, RoutedEventArgs e)
        {
            CustomerEditWindow window = new CustomerEditWindow();
            if (window.ShowDialog() == true)
            {
                db.Dispose();
                db = new user128_dbEntities();
                cmbCustomer.ItemsSource = db.Customers.ToList();
            }
        }

        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDeliveryAddress.Text))
            {
                MessageBox.Show("Введите адрес доставки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    // Создание заказа
                    Orders order = new Orders();
                    order.CustomerId = selectedCustomer.Id;
                    order.EmployeeId = AuthHelper.CurrentUser.Id;
                    order.OrderDate = DateTime.Now;
                    order.Status = "Новый";
                    order.DeliveryAddress = txtDeliveryAddress.Text;
                    order.Notes = txtNotes.Text;
                    order.TotalAmount = cartItems.Sum(item => item.Subtotal);

                    db.Orders.Add(order);
                    db.SaveChanges();

                    // Создание позиций заказа
                    foreach (var cartItem in cartItems)
                    {
                        OrderItems orderItem = new OrderItems();
                        orderItem.OrderId = order.Id;
                        orderItem.ProductId = cartItem.Product.Id;
                        orderItem.Quantity = cartItem.Quantity;
                        orderItem.Price = cartItem.Product.Price;
                        orderItem.Subtotal = cartItem.Subtotal;

                        db.OrderItems.Add(orderItem);

                        // Уменьшение количества товара на складе
                        var product = db.Products.Find(cartItem.Product.Id);
                        if (product != null)
                        {
                            if (product.Quantity >= cartItem.Quantity)
                            {
                                product.Quantity -= cartItem.Quantity;

                                // Запись движения товара
                                StockMovements movement = new StockMovements();
                                movement.ProductId = product.Id;
                                movement.MovementType = "Расход";
                                movement.Quantity = cartItem.Quantity;
                                movement.MovementDate = DateTime.Now;
                                movement.UserId = AuthHelper.CurrentUser.Id;
                                movement.OrderId = order.Id;
                                movement.Notes = $"Продажа по заказу №{order.Id}";

                                db.StockMovements.Add(movement);
                            }
                            else
                            {
                                transaction.Rollback();
                                MessageBox.Show($"Недостаточно товара '{product.Name}' на складе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    MessageBox.Show($"Заказ №{order.Id} успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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


