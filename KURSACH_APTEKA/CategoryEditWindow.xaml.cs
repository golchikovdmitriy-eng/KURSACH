using System;
using System.Windows;

namespace KURSACH_APTEKA
{
    public partial class CategoryEditWindow : Window
    {
        private Categories category;
        private user128_dbEntities db;

        public CategoryEditWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
        }

        public CategoryEditWindow(Categories category) : this()
        {
            this.category = category;
            LoadCategory();
        }

        private void LoadCategory()
        {
            if (category != null)
            {
                txtName.Text = category.Name;
                txtDescription.Text = category.Description;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название категории", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (category == null)
                {
                    category = new Categories();
                    db.Categories.Add(category);
                }
                else
                {
                    category = db.Categories.Find(category.Id);
                }

                category.Name = txtName.Text;
                category.Description = txtDescription.Text;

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


