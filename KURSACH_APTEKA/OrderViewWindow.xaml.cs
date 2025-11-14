using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KURSACH_APTEKA
{
    public partial class OrderViewWindow : Window
    {
        private Orders order;
        private user128_dbEntities db;

        public OrderViewWindow(Orders order)
        {
            InitializeComponent();
            this.order = order;
            db = new user128_dbEntities();
            LoadOrder();
        }

        private void LoadOrder()
        {
            DataContext = order;
            dgOrderItems.ItemsSource = db.OrderItems
                .Where(oi => oi.OrderId == order.Id)
                .Include("Products")
                .ToList();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            db?.Dispose();
            base.OnClosed(e);
        }
    }
}

