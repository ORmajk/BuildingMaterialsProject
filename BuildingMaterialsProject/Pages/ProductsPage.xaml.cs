using BuildingMaterialsProject.AppData;
using System;
using System.Collections.Generic;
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

namespace BuildingMaterialsProject.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            lv.ItemsSource = AppConnect.db.Products.ToList();
        }
        private void lv_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lv.SelectedItem is Products p)
                AppFrame.main.Navigate(new ProductDetailsPage(p));
        }

        private void btnCart_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.main.Navigate(new CartPage());
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.user = null;
            AppFrame.main.Navigate(new AuthorizationPage());
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
           

        }

        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string q = tbSearch.Text.Trim().ToLower();
            lv.ItemsSource = AppConnect.db.Products.Where(p => p.name_product.ToLower().Contains(q)).ToList();
        }
    }
}
