using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.WinForms.DTO
{
    public class OrderItem
    {
        private int orderid;
        private string ordernumber;
        private int product;
        private string productname;
        private int quantity;
        private decimal unitprice;

        public int OrderId {  get { return orderid; } set { orderid = value; } }
        public string OrderNumber { get { return ordernumber; } set { ordernumber = value; } }
        public int Product { get { return product; } set { product = value; } }
        public string ProductName { get { return productname; } set { productname = value; } }
        public int Quantity { get { return quantity; } set { quantity = value; } }
        public decimal Unitprice { get { return unitprice; } set { unitprice = value; } }
    }
}
