using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.DTO
{
    public class OrderItem
    {
        private int orderid;
        private int product;
        private int quantity;
        private decimal unitprice;

        public int OrderId {  get { return orderid; } set { orderid = value; } }
        public int Product { get { return product; } set { product = value; } }
        public int Quantity { get { return quantity; } set { quantity = value; } }
        public decimal Unitprice { get { return unitprice; } set { unitprice = value; } }
        public OrderItem(int order, int product, int quantity, decimal unitprice)
        {
            this.orderid = order;
            this.product = product;
            this.quantity = quantity;
            this.unitprice = unitprice;
        }
    }
}
