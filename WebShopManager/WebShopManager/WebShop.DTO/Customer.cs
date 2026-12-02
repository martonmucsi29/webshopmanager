using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.DTO
{
    public class Customer
    {
        private int customerid;
        private string email;
        private string customername;
        private string city;

        public int CustomerId { get { return customerid; } set { customerid = value; } }
        public string Email { get { return email; } set { email = value; } }
        public string Customername { get { return customername; } set {customername = value; } }
        public string City { get { return city; } set { city = value; } }
        
        public Customer(int customerid, string email, string customername, string city)
        {
            this.customerid = customerid;
            this.email = email;
            this.customername = customername;
            this.city = city;   
        }
    }
}
