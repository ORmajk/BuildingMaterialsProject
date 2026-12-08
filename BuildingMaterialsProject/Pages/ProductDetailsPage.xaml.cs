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
    /// Логика взаимодействия для ProductDetailsPage.xaml
    /// </summary>
    public partial class ProductDetailsPage : Page
    {
        private Products _p;

        public ProductDetailsPage(Products p)
        {
            InitializeComponent();
            _p = p;
            tbName.Text = p.name_product;
            //tbPrice.Text = $"{p.FinalPrice:N2} ₽";
            img.Source = new System.Windows.Media.Imaging
                .BitmapImage(new System.Uri(p.ImagePath, System.UriKind.Relative));
            //cbSize.ItemsSource = p.AvailableSizes;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!(cbSize.SelectedItem is Stock_Items st)) return;
            if (!int.TryParse(tbQty.Text, out int q) || q <= 0) return;
            if (q > st.quantity_in_stock) { MessageBox.Show("Мало на складе"); return; }

            AppConnect.Cart.Add(new CartItem
            {
                StockItemId = st.id,
                ProductName = _p.name_product,
                quantity = q,
                //price_for_one_stock = _p.FinalPrice
            });
            MessageBox.Show("Добавлено");
        }
    }
}
