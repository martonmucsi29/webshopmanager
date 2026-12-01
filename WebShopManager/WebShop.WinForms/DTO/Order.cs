using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.WinForms.DTO
{
    public class Order
    {
        private int orderid;
        private string ordernumber;
        private DateTime orderdate;
        private int customer;
        private string status;

        public int OrderId { get { return orderid; } set { orderid = value; } }
        public string OrderNumber { get { return ordernumber; } set {ordernumber = value; } }
        public DateTime OrderDate { get { return orderdate; } set { orderdate = value; } }
        public int Customer { get { return customer; } set { customer = value; } }
        public string Status { get { return status; } set { status = value; } }

    }
}
