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
        public static string connectionstring = @"Server=localhost;Port=3306;Database=wsmanager;UserID=root;pwd=;";
        public static void DBConnection(List<Category> categories, List<Product> products, List<Customer> customers, List<Order> orders, List<OrderItem> orderItems)
        {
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
        public static void ExpensiveAndCheapest()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string queryex = $"SELECT productname, ROUND(listprice, 0) FROM products ORDER BY listprice DESC LIMIT 1";
                string querych = $"SELECT productname, ROUND(listprice, 0) FROM products ORDER BY listprice ASC LIMIT 1";
                string avg = $"SELECT ROUND(avg(listprice), 0) FROM products";

                using (MySqlCommand command = new MySqlCommand(queryex, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString(0);
                            decimal price = reader.GetDecimal(1);

                            Console.WriteLine($"A legdrágább termék: {name}, ára: {price} Ft");
                        }
                    }
                    command.ExecuteNonQuery();
                }
                using (MySqlCommand command = new MySqlCommand(querych, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString(0);
                            decimal price = reader.GetDecimal(1);
                            Console.WriteLine($"A legolcsóbb termék: {name}, ára: {price} Ft");
                        }
                    }
                    command.ExecuteNonQuery();
                }
                using (MySqlCommand command = new MySqlCommand(avg, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal avgprice = reader.GetDecimal(0);
                            Console.WriteLine($"Átlag ár: {avgprice} Ft");
                        }
                    }
                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }
        public static void BiggestAndSmallest()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string querybig = $"SELECT o.ordernumber, c.customername, o.orderdate, SUM(oi.unitprice * oi.quantity) FROM orderitems oi JOIN orders o ON o.orderid = oi.orderid JOIN customers c ON c.customerid = o.customerid GROUP BY oi.orderid ORDER BY SUM(oi.unitprice * oi.quantity) DESC LIMIT 1";
                string querysmall = $"SELECT o.ordernumber, c.customername, o.orderdate, SUM(oi.unitprice * oi.quantity) FROM orderitems oi JOIN orders o ON o.orderid = oi.orderid JOIN customers c ON c.customerid = o.customerid GROUP BY oi.orderid ORDER BY SUM(oi.unitprice * oi.quantity) ASC LIMIT 1";
                string avg = $"SELECT ROUND(AVG(vegosszeg),0) FROM ( SELECT SUM(oi.unitprice * oi.quantity) AS vegosszeg FROM orderitems oi GROUP BY oi.orderid ) AS rendelesek";

                    using (MySqlCommand command = new MySqlCommand(querybig, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string onumber = reader.GetString(0);
                                string cname = reader.GetString(1);
                                DateTime odate = reader.GetDateTime(2);
                                int price = reader.GetInt32(3);

                                Console.WriteLine($"LEGNAGYOBB RENDELES\r\n-----------------------------------------\nRendelésazonosító: {onumber}\nVásárló: {cname}\nDátum: {odate}\nVégösszeg: {price} Ft");
                            }
                        }
                        command.ExecuteNonQuery();
                    }
                    using (MySqlCommand command = new MySqlCommand(querysmall, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                            string onumber = reader.GetString(0);
                            string cname = reader.GetString(1);
                            DateTime odate = reader.GetDateTime(2);
                            int price = reader.GetInt32(3);

                            Console.WriteLine($"LEGKISEBB RENDELES\r\n-----------------------------------------\nRendelésazonosító: {onumber}\naVásárló: {cname}\nDátum: {odate}\nVégösszeg: {price} Ft");
                        }
                        }
                        command.ExecuteNonQuery();
                    }
                    using (MySqlCommand command = new MySqlCommand(avg, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal avgprice = reader.GetDecimal(0);
                                Console.WriteLine($"-----------------------------------------\r\nAtlagos rendelesi ertek: {avgprice} Ft\r\n-----------------------------------------");
                            }
                        }
                        command.ExecuteNonQuery();
                    }
                    connection.Close();
                }
            }
        }
    }