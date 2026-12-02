using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class DatabaseService
    {
        public static void DBConnection(List<Category> categories, List<Product> products, List<Customer> customers, List<Order> orders, List<OrderItem> orderItems)
        {
            string connectionstring = @"Server=localhost;Port=3307;Database=wsmanager;UserID=root;pwd=;";
            using(MySqlConnection conn = new MySqlConnection(connectionstring))
            {
                conn.Open();
                foreach(var cat in categories)
                {
                    string query = @"INSERT INTO categories (categoryname) VALUES (@categoryname)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@categoryname", cat.CategoryName);
                        cmd.ExecuteNonQuery();
                    }
                }
                foreach(var p in products)
                {
                    string query = @"INSERT INTO products(productcode, productname, categoryid, unit, listprice) VALUES (@productcode, @productname, @categoryid, @unit, @listprice)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@productcode", p.ProductCode);
                        cmd.Parameters.AddWithValue("@productname", p.ProductName);
                        cmd.Parameters.AddWithValue("@categoryid", p.Category);
                        cmd.Parameters.AddWithValue("@unit", p.Unit);
                        cmd.Parameters.AddWithValue("@listprice", p.ListPrice);
                        cmd.ExecuteNonQuery();
                    }
                }
                foreach (var cu in customers)
                {
                    string query = @"INSERT INTO customers (email, customername, city) VALUES (@email, @customername, @city)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", cu.Email);
                        cmd.Parameters.AddWithValue("@customername", cu.Customername);
                        cmd.Parameters.AddWithValue("@city", cu.City);
                        cmd.ExecuteNonQuery();
                    }
                }
                foreach (var o in orders)
                {
                    string query = @"INSERT INTO orders(ordernumber, orderdate, customerid) VALUES (@ordernumber, @orderdate, @customerid)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ordernumber", o.OrderNumber);
                        cmd.Parameters.AddWithValue("@orderdate", o.OrderDate);
                        cmd.Parameters.AddWithValue("@customerid", o.Customer);
                        cmd.ExecuteNonQuery();
                    }
                }
                foreach (var oi in orderItems)
                {
                    string query = @"INSERT INTO orderitems(orderid, productid, quantity, unitprice) VALUES (@orderid, @productid, @quantity, @unitprice)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@orderid", oi.OrderId);
                        cmd.Parameters.AddWithValue("@productid", oi.Product);
                        cmd.Parameters.AddWithValue("@quantity", oi.Quantity);
                        cmd.Parameters.AddWithValue("@unitprice", oi.Unitprice);
                        cmd.ExecuteNonQuery();
                    }
                }

                conn.Close();
            }
        }
    }
}
