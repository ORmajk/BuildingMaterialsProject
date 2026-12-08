using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingMaterialsProject.AppData
{
    internal class AppConnect
    {
        public static user07Entities db;
        public static Users user;

        public static System.Collections.Generic.List<CartItem> Cart = new System.Collections.Generic.List<CartItem>();

    }

    public partial class Users
    {
        public string FIO => $"{syrname} {firstname}".Trim();
    }

    public partial class Order_Stock_Items
    {
        public decimal? Sum =>(decimal) quantity * price_for_one;
    }

    public partial class Orders
    {
        public decimal? TotalSum => Order_Stock_Items.Sum(i => i.Sum);
    }

    public partial class Products
    {
        public string ImagePath => string.IsNullOrEmpty(image) ? "/Images/picture.png" : $"/Images/{image}";
    }

    public class CartItem
    {
        public int StockItemId { get; set; }
        public string ProductName { get; set; }
        public int quantity { get; set; }
        public decimal price_for_one_stock { get; set; }
        public decimal Sum => quantity * price_for_one_stock;
    }
}
