using atmpt4.Helpers;
using atmpt4.Interfaces;
using atmpt4.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace atmpt4.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreateEditProductpage.xaml
    /// </summary>
    public partial class CreateEditProductpage : Page, IPagable
    {
        public Product? Product { get; set; }
        public string PageTitle => Product != null ? $"{Product.ProductNaming.Name}: редактирование" : "Добавить товар";

        private string? _imageName;
        private string? _imagePath;

        public CreateEditProductpage(Product? product)
        {
            Product = product;
            InitializeComponent();

            PrepareFields();
        }

        private void PrepareFields()
        {
            CategoryBox.ItemsSource = DbControl.GetCategoriesList();
            SupplierBox.ItemsSource = DbControl.GetSuppliersList();
            ManufacturerBox.ItemsSource = DbControl.GetManufacturersList();
            ProductNamingBox.ItemsSource = DbControl.GetProductNamingsList();
            MeasureUnitBox.ItemsSource = DbControl.GetMeasureUnitsList();

            if (Product != null)
            {
                ArticleBox.Text = Product.Article;
                ImageName.Text = Product.Image ?? "Выберите изображение...";
                CategoryBox.SelectedItem = Product.Category;
                SupplierBox.SelectedItem = Product.Supplier;
                ManufacturerBox.SelectedItem = Product.Manufacturer;
                ProductNamingBox.SelectedItem = Product.ProductNaming;
                MeasureUnitBox.SelectedItem = Product.MeasureUnit;
                PriceBox.Text = Product.Price.ToString();
                DescriptionBox.Text = Product.Description;
                DiscountBox.Text = Product.Discount.ToString();
                QuantityBox.Text = Product.Quantity.ToString();
            }
            else
            {
                ImageName.Text = "Выберите изображение...";
            }
        }

        private void OnGoBack(object sender, RoutedEventArgs e)
        {
            SetPage(new ProductsPage());
        }

        private void OnUpload(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if (openFileDialog.ShowDialog() == true)
            {
                _imageName = openFileDialog.SafeFileName;
                _imagePath = openFileDialog.FileName;
            }

            ImageName.Text = _imageName;
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            string? guidName = null;

            if (_imagePath != null)
            {
                guidName = Guid.NewGuid().ToString() + Path.GetExtension(_imagePath);
                string destinationURI = Path.Combine(Directory.GetCurrentDirectory(), "Images", guidName);

                File.Copy(_imagePath, destinationURI, true);
            }

            Product newProduct = new Product(
                ArticleBox.Text,
                (ProductNamingBox.SelectedItem as ProductNaming).Id,
                (MeasureUnitBox.SelectedItem as MeasureUnit).Id,
                Convert.ToDecimal(PriceBox.Text),
                (SupplierBox.SelectedItem as Supplier).Id,
                (ManufacturerBox.SelectedItem as Manufacturer).Id,
                (CategoryBox.SelectedItem as Category).Id,
                Convert.ToInt32(DiscountBox.Text),
                Convert.ToInt32(QuantityBox.Text),
                DescriptionBox.Text,
                guidName
                );

            if (Product != null)
            {
                DbControl.EditProduct(Product, newProduct);
                SetPage(new ProductsPage());
                MessageBox.Show("Вы изменили данные о товаре", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            else
            {
                DbControl.CreateProduct(newProduct);
                SetPage(new ProductsPage());
                MessageBox.Show("Вы добавили товар", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SetPage(IPagable page)
        {
            MainWindow? mainWindow = Window.GetWindow(this) as MainWindow;

            if (mainWindow != null)
            {
                mainWindow.CurrentPage = page;
                mainWindow.TitleBlock.Text = mainWindow.CurrentPage.PageTitle;
                NavigationService.Navigate(page);
            }
        }
    }
}
