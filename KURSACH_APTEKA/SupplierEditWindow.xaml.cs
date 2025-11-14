using System;
using System.Windows;

namespace KURSACH_APTEKA
{
    public partial class SupplierEditWindow : Window
    {
        private Suppliers supplier;
        private user128_dbEntities db;

        public SupplierEditWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
        }

        public SupplierEditWindow(Suppliers supplier) : this()
        {
            this.supplier = supplier;
            LoadSupplier();
        }

        private void LoadSupplier()
        {
            if (supplier != null)
            {
                txtName.Text = supplier.Name;
                txtContactPerson.Text = supplier.ContactPerson;
                txtPhone.Text = supplier.Phone;
                txtEmail.Text = supplier.Email;
                txtAddress.Text = supplier.Address;
                txtINN.Text = supplier.INN;
                chkIsActive.IsChecked = supplier.IsActive;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название компании", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (supplier == null)
                {
                    supplier = new Suppliers();
                    db.Suppliers.Add(supplier);
                }
                else
                {
                    supplier = db.Suppliers.Find(supplier.Id);
                }

                supplier.Name = txtName.Text;
                supplier.ContactPerson = txtContactPerson.Text;
                supplier.Phone = txtPhone.Text;
                supplier.Email = txtEmail.Text;
                supplier.Address = txtAddress.Text;
                supplier.INN = txtINN.Text;
                supplier.IsActive = chkIsActive.IsChecked ?? true;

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


