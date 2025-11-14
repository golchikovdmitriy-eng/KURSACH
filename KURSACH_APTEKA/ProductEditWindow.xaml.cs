using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace KURSACH_APTEKA
{
    public partial class ProductEditWindow : Window
    {
        private Products product;
        private user128_dbEntities db;
        private string selectedImagePath;

        public ProductEditWindow()
        {
            InitializeComponent();
            db = new user128_dbEntities();
            selectedImagePath = null;
            LoadData();
        }

        public ProductEditWindow(Products product) : this()
        {
            this.product = product;
            LoadProduct();
        }

        private void LoadData()
        {
            cmbCategory.ItemsSource = db.Categories.ToList();
            cmbCategory.DisplayMemberPath = "Name";
            cmbCategory.SelectedValuePath = "Id";
            
            cmbSupplier.ItemsSource = db.Suppliers.ToList();
            cmbSupplier.DisplayMemberPath = "Name";
            cmbSupplier.SelectedValuePath = "Id";
        }

        private void LoadProduct()
        {
            if (product != null)
            {
                txtName.Text = product.Name;
                txtDescription.Text = product.Description;
                cmbCategory.SelectedValue = product.CategoryId;
                cmbCategory.DisplayMemberPath = "Name";
                cmbCategory.SelectedValuePath = "Id";
                cmbSupplier.SelectedValue = product.SupplierId;
                cmbSupplier.DisplayMemberPath = "Name";
                cmbSupplier.SelectedValuePath = "Id";
                txtPrice.Text = product.Price.ToString();
                txtQuantity.Text = product.Quantity.ToString();
                txtUnit.Text = product.Unit;
                dpExpiryDate.SelectedDate = product.ExpiryDate;
                txtManufacturer.Text = product.Manufacturer;
                txtBarcode.Text = product.Barcode;
                chkRequiresPrescription.IsChecked = product.RequiresPrescription;
                chkIsActive.IsChecked = product.IsActive;
                
                // Загрузка изображения
                if (!string.IsNullOrWhiteSpace(product.ImagePath) && File.Exists(product.ImagePath))
                {
                    selectedImagePath = product.ImagePath;
                    LoadImage(product.ImagePath);
                }
            }
        }

        private void LoadImage(string imagePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                imgProduct.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (product == null)
                {
                    product = new Products();
                    product.CreatedDate = DateTime.Now;
                    db.Products.Add(product);
                }
                else
                {
                    product = db.Products.Find(product.Id);
                    product.UpdatedDate = DateTime.Now;
                }

                product.Name = txtName.Text;
                product.Description = txtDescription.Text;
                product.CategoryId = ((Categories)cmbCategory.SelectedItem).Id;
                product.SupplierId = cmbSupplier.SelectedItem != null ? ((Suppliers)cmbSupplier.SelectedItem).Id : (int?)null;
                product.Price = price;
                product.Quantity = quantity;
                product.Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "шт." : txtUnit.Text;
                product.ExpiryDate = dpExpiryDate.SelectedDate;
                product.Manufacturer = txtManufacturer.Text;
                product.Barcode = txtBarcode.Text;
                product.RequiresPrescription = chkRequiresPrescription.IsChecked ?? false;
                product.IsActive = chkIsActive.IsChecked ?? true;
                
                // Сохранение пути к изображению
                product.ImagePath = selectedImagePath;

                db.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы (*.*)|*.*";
            openFileDialog.FilterIndex = 1;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Создаем папку для изображений, если её нет
                    string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    // Генерируем уникальное имя файла
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(openFileDialog.FileName);
                    string destinationPath = Path.Combine(imagesFolder, fileName);

                    // Копируем файл в папку приложения
                    File.Copy(openFileDialog.FileName, destinationPath, true);

                    // Сохраняем путь к изображению
                    selectedImagePath = destinationPath;

                    // Загружаем изображение для предпросмотра
                    LoadImage(destinationPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnRemoveImage_Click(object sender, RoutedEventArgs e)
        {
            selectedImagePath = null;
            imgProduct.Source = null;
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

