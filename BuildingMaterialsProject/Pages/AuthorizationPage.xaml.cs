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
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var u = AppConnect.db.Users.FirstOrDefault(x => x.login == tbLogin.Text.Trim());
            if (u == null)
            {
                MessageBox.Show("Нет такого"); return;
            }

            AppConnect.user = u;
            AppFrame.main.Navigate(u.id_role == 3 ? (Page)new ProductsPage() : new OrderPage());
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.user = null;
            AppFrame.main.Navigate(new ProductsPage());
        }
    }
}
