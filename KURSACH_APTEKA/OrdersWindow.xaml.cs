using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KURSACH_APTEKA
{
    public partial class OrdersWindow : Window
    {
        private user128_dbEntities db;

        public OrdersWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                dgOrders.ItemsSource = db.Orders
                    .Include("Customers")
                    .Include("Users")
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders order)
            {
                OrderViewWindow window = new OrderViewWindow(order);
                window.ShowDialog();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        protected override void OnClosed(EventArgs e)
        {
            db?.Dispose();
            base.OnClosed(e);
        }
    }
}


