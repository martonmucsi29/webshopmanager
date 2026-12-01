using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop.DTO;
using WebShop.Logic;

namespace WebShop.WriteOut
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var csvReader = new CSVReader();
            string productfile = "products.csv";
            string orderfile = "orders.csv";
            List<Category> Categories = new List<Category>();
            List<Product> Products = new List<Product>();
            List<Customer> Customers = new List<Customer>();
            List<Order> Orders = new List<Order>();
            List<OrderItem> OrderItems = new List<OrderItem>();
            Categories = csvReader.CategoriesReader(productfile);
            Products = csvReader.ProductsReader(productfile, Categories);
            Customers = csvReader.CustomerReader(orderfile);
            Orders = csvReader.OrderReader(orderfile, Customers);
            OrderItems = csvReader.OrderItemReader(orderfile, Products, Orders);


            foreach (var category in Categories)
            {
                Console.WriteLine($"{category.CategoryId} | {category.CategoryName}");
            }
            foreach (var product in Products)
            {
                Console.WriteLine($"{product.ProductId} | {product.ProductCode} | {product.ProductName} | {product.Category} | {product.Unit} | {product.ListPrice}");
            }
            foreach (var customer in Customers)
            {
                Console.WriteLine($"{customer.CustomerId} | {customer.Customername} | {customer.Email} | {customer.City}");
            }

            foreach(var order in Orders)
            {
                Console.WriteLine($"{order.OrderId} | {order.OrderNumber} | {order.OrderDate} | {order.Customer}");
            }
            foreach(var orderitem in OrderItems)
            {
                Console.WriteLine($"{orderitem.OrderId} | {orderitem.Product} | {orderitem.Quantity} | {orderitem.Unitprice}");
            }
            DatabaseService.DBConnection(Categories, Products, Customers, Orders, OrderItems);
        }
    }
}
