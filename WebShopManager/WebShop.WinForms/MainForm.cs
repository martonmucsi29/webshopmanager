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
        public static string connectionstring = @"Server=localhost;Port=3306;Database=wsmanager;UserID=root;pwd=;";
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
            using (MySqlConnection connection = new MySqlConnection(connectionstring))
            {
                connection.Open();

                string query = "SELECT * FROM categories";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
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
            databaseGrid.DataSource = Categories;
        }

    }
}
