using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.DTO
{
    public class Product
    {
        private int productid;
        private string productcode;
        private string productname;
        private int category;
        private string unit;
        private decimal listprice;

        public int ProductId { get { return productid; } set { productid = value; } }
        public string ProductCode { get { return productcode; } set {productcode = value; } }
        public string ProductName { get { return productname; } set {ProductName = value; } }
        public int Category { get { return category; } set {category = value; } }
        public string Unit { get { return unit; } set {unit = value; } }
        public decimal ListPrice { get { return listprice; } set {listprice = value; } }

        public Product(int productid, string productcode, string productname, int category, string unit, decimal listprice)
        {
            this.productid = productid;
            this.productcode = productcode;
            this.productname = productname;
            this.category = category;
            this.unit = unit;
            this.listprice = listprice;
        }
    }
}
