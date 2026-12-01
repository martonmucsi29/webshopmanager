using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.DTO
{
    public class Order
    {
        private int orderid;
        private string ordernumber;
        private DateTime orderdate;
        private int customer;

        public int OrderId { get { return orderid; } set { orderid = value; } }
        public string OrderNumber { get { return ordernumber; } set {ordernumber = value; } }
        public DateTime OrderDate { get { return orderdate; } set { orderdate = value; } }
        public int Customer { get { return customer; } set { customer = value; } }

        public Order(int orderid, string ordernumber, DateTime orderdate, int customer)
        {
            this.orderid = orderid;
            this.ordernumber = ordernumber;
            this.orderdate = orderdate;
            this.customer = customer;
        }
    }
}
