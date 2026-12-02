using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using WebShop.WinForms.DTO;

namespace WebShop.WinForms
{
    public partial class MainForm : Form
    {
        public static string connectionstring = @"Server=localhost;Port=3307;Database=wsmanager;UserID=root;pwd=;";
        List<Category> Categories = new List<Category>();
        List<Product> Products = new List<Product>();
        List<Customer> Customers = new List<Customer>();
        List<Order> Orders = new List<Order>();
        List<OrderItem> OrderItems = new List<OrderItem>();
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
        private void Categories_Show(object sender, EventArgs e)
        {
            Categories.Clear();

            using (MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string query = "SELECT * FROM categories";

                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    query += " WHERE categoryname LIKE @categoryname";
                }

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (!string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        command.Parameters.AddWithValue("@categoryname", "%" + textBox1.Text + "%");
                    }

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var category = new Category();
                            category.CategoryId = reader.GetInt32(0);
                            category.CategoryName = reader.GetString(1);

                            Categories.Add(category);
                        }
                    }
                }
            }
            databaseGrid.DataSource = null;
            databaseGrid.DataSource = Categories;
        }
        private void Products_Show(object sender, EventArgs e)
        {   
            Products.Clear();
            using(MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string query = "SELECT * FROM products";

                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    query += " WHERE productname LIKE @productname";
                }

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (!string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        command.Parameters.AddWithValue("@productname", "%" + textBox1.Text + "%");
                    }

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var product = new Product();
                            product.ProductId = reader.GetInt32(0);
                            product.ProductCode = reader.GetString(1);
                            product.ProductName = reader.GetString(2);
                            product.Category = reader.GetInt32(3);
                            product.Unit = reader.GetString(4);
                            product.ListPrice = reader.GetDecimal(5);

                            Products.Add(product);
                        }
                    }
                }
            }
            databaseGrid.DataSource = null;
            databaseGrid.DataSource = Products;
        }
        private void Customers_Show (object sender, EventArgs e)
        {
            Customers.Clear();
            using (MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string query = "SELECT * FROM customers";

                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    query += " WHERE customername LIKE @customername";
                }

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (!string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        command.Parameters.AddWithValue("@customername", "%" + textBox1.Text + "%");
                    }

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var customer = new Customer();
                            customer.CustomerId = reader.GetInt32(0);
                            customer.Email = reader.GetString(1);
                            customer.Customername = reader.GetString(2);
                            customer.City = reader.GetString(3);
                            
                            Customers.Add(customer);
                        }
                    }
                }
            }
            databaseGrid.DataSource = null;
            databaseGrid.DataSource = Customers;
        }
        private void Orders_Show(object sender, EventArgs e)
        {
            Orders.Clear();
            using (MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string query = "SELECT * FROM orders";

                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    query += " WHERE ordernumber LIKE @ordernumber";
                }

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (!string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        command.Parameters.AddWithValue("@ordernumber", "%" + textBox1.Text + "%");
                    }

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var order = new Order();
                            order.OrderId = reader.GetInt32(0);
                            order.OrderNumber = reader.GetString(1);
                            order.OrderDate = reader.GetDateTime(2);
                            order.Customer = reader.GetInt32(3);
                            order.Status = reader.GetString(4);

                            Orders.Add(order);
                        }
                    }
                }
            }
            databaseGrid.DataSource = null;
            databaseGrid.DataSource = Orders;
        }
        private void Orderitems_Show(object sender, EventArgs e)
        {
            OrderItems.Clear();
            using (MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string query = "SELECT oi.orderid, o.ordernumber, oi.productid, p.productname, oi.quantity, oi.unitprice FROM orderitems oi JOIN products p ON p.productid = oi.productid JOIN orders o ON o.orderid = oi.orderid";

                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    query += " WHERE o.ordernumber LIKE @ordernumber";
                }

                query += " ORDER BY o.ordernumber ASC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (!string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        command.Parameters.AddWithValue("@ordernumber", "%" + textBox1.Text + "%");
                    }

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var orderitem = new OrderItem();
                            orderitem.OrderId = reader.GetInt32(0);
                            orderitem.OrderNumber = reader.GetString(1);
                            orderitem.Product = reader.GetInt32(2);
                            orderitem.ProductName = reader.GetString(3);
                            orderitem.Quantity = reader.GetInt32(4);
                            orderitem.Unitprice = reader.GetDecimal(5);

                            OrderItems.Add(orderitem);
                        }
                    }
                }
            }
            databaseGrid.DataSource = null;
            databaseGrid.DataSource = OrderItems;
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (databaseGrid.DataSource == Categories)
                {
                    Categories_Show(sender, e);
                }
                else if (databaseGrid.DataSource == Products)
                {
                    Products_Show(sender, e);
                }
                else if(databaseGrid.DataSource == Customers){
                    Customers_Show(sender, e);
                }
                else if (databaseGrid.DataSource == Orders)
                {
                    Orders_Show(sender, e);
                }
                else if (databaseGrid.DataSource == OrderItems)
                {
                    Orderitems_Show(sender, e);
                }
            }
        }
        private void Close_Window (object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
