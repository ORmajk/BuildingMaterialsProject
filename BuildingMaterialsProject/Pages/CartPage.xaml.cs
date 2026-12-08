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
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            lv.ItemsSource = AppConnect.Cart;
            tbTotal.Text = $"Итого: {AppConnect.Cart.Sum(i => i.Sum):N2} ₽";

        }

        private void btnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if(AppConnect.Cart.Count == 0) return;

            var order = new Orders
            {
                number_order = (AppConnect.db.Orders.Max(o => (int?)o.number_order) ?? 0) + 1,
                date_order = DateTime.Now,
                id_user = AppConnect.user.id,
            };
            AppConnect.db.Orders.Add(order);
            AppConnect.db.SaveChanges();

            foreach (var ci in AppConnect.Cart)
            {
                AppConnect.db.Order_Stock_Items.Add(new Order_Stock_Items
                {
                    id_order = order.id,
                    id_stock_item = ci.StockItemId,
                    quantity = ci.quantity,
                    price_for_one = ci.price_for_one_stock,
                });
                AppConnect.db.Stock_Items.Find(ci.StockItemId).quantity_in_stock = ci.quantity;
            }
            AppConnect.db.SaveChanges();
            AppConnect.Cart.Clear();
            MessageBox.Show("Оформлено");
            AppFrame.main.Navigate(new ProductsPage());
        }


        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.main.Navigate(new ProductsPage());
        }
    }
}
