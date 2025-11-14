using System;
using System.Windows;

namespace KURSACH_APTEKA
{
    public partial class CustomerEditWindow : Window
    {
        private Customers customer;
        private user128_dbEntities db;

        public CustomerEditWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
        }

        public CustomerEditWindow(Customers customer) : this()
        {
            this.customer = customer;
            LoadCustomer();
        }

        private void LoadCustomer()
        {
            if (customer != null)
            {
                txtFullName.Text = customer.FullName;
                txtPhone.Text = customer.Phone;
                txtEmail.Text = customer.Email;
                txtAddress.Text = customer.Address;
                dpDateOfBirth.SelectedDate = customer.DateOfBirth;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (customer == null)
                {
                    customer = new Customers();
                    customer.CreatedDate = DateTime.Now;
                    db.Customers.Add(customer);
                }
                else
                {
                    customer = db.Customers.Find(customer.Id);
                }

                customer.FullName = txtFullName.Text;
                customer.Phone = txtPhone.Text;
                customer.Email = txtEmail.Text;
                customer.Address = txtAddress.Text;
                customer.DateOfBirth = dpDateOfBirth.SelectedDate;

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


