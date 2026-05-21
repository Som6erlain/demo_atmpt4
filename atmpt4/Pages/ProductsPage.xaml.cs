using atmpt4.Helpers;
using atmpt4.Interfaces;
using atmpt4.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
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
using System.Windows.Shapes;

namespace atmpt4.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page, IPagable
    {
        public string PageTitle => "Каталог товаров";

        public string SearchText { get; set; } = "";
        public int SortIndex { get; set; } = 0;
        public int FiltersIndex { get; set; } = 0;


        public ProductsPage()
        {
            InitializeComponent();

            ProductsList.ItemsSource = null;
            ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FiltersIndex);

            if (MainWindow.User != null && MainWindow.User.RoleId != 3)
            {
                FiltersBlock.Visibility = Visibility.Visible;
                List<Supplier> suppliers = DbControl.GetSuppliersList();
                suppliers.Insert(0, new Supplier(0, "Все поставщики"));
                FilterBox.ItemsSource = suppliers;

                if (MainWindow.User.RoleId == 1)
                {
                    AddProductButton.Visibility = Visibility.Visible;
                }
            }
        }

        private void OnEditProduct(object sender, MouseButtonEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
            {
                SetPage(new CreateEditProductpage(ProductsList.SelectedItem as Product));
            }
        }
        private void OnAddProduct(object sender, RoutedEventArgs e)
        {
            SetPage(new CreateEditProductpage(null));
        }

        private void OnSearch(object sender, TextChangedEventArgs e)
        {
            SearchText = SearchBox.Text.Trim().ToLower();
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FiltersIndex);
            }
        }

        private void OnSort(object sender, SelectionChangedEventArgs e)
        {
            SortIndex = SortBox.SelectedIndex;
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FiltersIndex);
            }
        }

        private void OnFilter(object sender, SelectionChangedEventArgs e)
        {
            FiltersIndex = (FilterBox.SelectedItem as Supplier).Id;
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FiltersIndex);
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
