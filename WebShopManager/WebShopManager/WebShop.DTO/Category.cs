using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.DTO
{
    public class Category
    {
        private int categoryid;
        private string categoryname;

        public int CategoryId { get {  return categoryid; } set { categoryid = value; } }
        public string CategoryName { get { return categoryname; } set {categoryname = value; } }

        public Category(int categoryid, string categoryname)
        {
            this.categoryid = categoryid;
            this.categoryname = categoryname;
        }
    }
}
