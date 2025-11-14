using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KURSACH_APTEKA
{
    public partial class CustomersWindow : Window
    {
        private user128_dbEntities db;

        public CustomersWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                var customers = db.Customers.ToList();

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string searchText = txtSearch.Text.ToLower();
                    customers = customers.Where(c =>
                        c.FullName.ToLower().Contains(searchText) ||
                        (c.Phone != null && c.Phone.ToLower().Contains(searchText)) ||
                        (c.Email != null && c.Email.ToLower().Contains(searchText))
                    ).ToList();
                }

                dgCustomers.ItemsSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadCustomers();
        }

        private void DgCustomers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customers customer)
            {
                CustomerEditWindow window = new CustomerEditWindow(customer);
                if (window.ShowDialog() == true)
                {
                    LoadCustomers();
                }
            }
        }

        private void BtnAddCustomer_Click(object sender, RoutedEventArgs e)
        {
            CustomerEditWindow window = new CustomerEditWindow();
            if (window.ShowDialog() == true)
            {
                LoadCustomers();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
        }

        protected override void OnClosed(EventArgs e)
        {
            db?.Dispose();
            base.OnClosed(e);
        }
    }
}


