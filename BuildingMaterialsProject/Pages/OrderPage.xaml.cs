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
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        { 
            lv.ItemsSource = AppConnect.db.Orders.OrderByDescending(o => o.date_order).ToList();
        }
        private void lv_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lv.SelectedItem is Orders o)
                AppFrame.main.Navigate(new AddOrderPage(o));
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.main.Navigate(new AddOrderPage(null));
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            if (!(lv.SelectedItem is Orders o)) return;
            AppConnect.db.Order_Stock_Items.RemoveRange(o.Order_Stock_Items);
            AppConnect.db.Orders.Remove(o);
            AppConnect.db.SaveChanges();
            Load();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.main.Navigate(new ProductsPage());
        }
    }
}
