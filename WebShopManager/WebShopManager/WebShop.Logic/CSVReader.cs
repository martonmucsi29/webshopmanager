using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class CSVReader
    {
        public List <Category> CategoriesReader(string productfile)
        {
            List<Category> categories = new List<Category>();

            using (var preader = new StreamReader(productfile))
            {
                string header = preader.ReadLine();
                int categoryid = 1;

                while (!preader.EndOfStream)
                {
                    string line = preader.ReadLine();
                    string[] rowData = line.Split(';');
                    
                    string categoryname = rowData[2];

                    if (!categories.Any(c => c.CategoryName == categoryname))
                    {
                        categories.Add(new Category(categoryid++, categoryname));
                    }

                }
                return categories;
            }
        }
        public List<Product> ProductsReader(string productfile, List<Category> categories)
        {
            List<Product> products = new List<Product>();

            var categorymap = categories.ToDictionary(
                c => c.CategoryName,
                c => c.CategoryId
                );

            using (var preader = new StreamReader(productfile))
            {
                string header = preader.ReadLine();
                int productid = 1;
                decimal listprice;

                while (!preader.EndOfStream)
                {
                    string line = preader.ReadLine();
                    string[] rowData = line.Split(';');

                    try
                    {
                        listprice = decimal.Parse(rowData[4]);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }


                    int categoryId = categorymap[rowData[2]];

                    Product termek = new Product(productid++, rowData[0], rowData[1], categoryId, rowData[3], listprice);
                    products.Add(termek);
                }
                return products;
            }
        }
        public List<Customer> CustomerReader(string ordersfile)
        {
            List<Customer> customers = new List<Customer>();

            using(var oreader = new StreamReader(ordersfile))
            {
                string header = oreader.ReadLine();
                int customerid = 1;

                while (!oreader.EndOfStream)
                {
                    string line = oreader.ReadLine();
                    string[] rowData = line.Split(';');

                    string customername = rowData[3];

                    if (!customers.Any(c => c.Customername == customername))
                    {
                        customers.Add(new Customer(customerid++, rowData[2], customername, rowData[4]));
                    }
                }
                return customers;
            }
        }
        public List<Order> OrderReader(string ordersfile, List<Customer> customers)
        {
            List <Order> orders = new List<Order>();

            var customermap = customers.ToDictionary(
                c => c.Customername,
                c => c.CustomerId
                );

            using (var oreader = new StreamReader(ordersfile))
            {
                string header = oreader.ReadLine();
                int orderid = 1;
                DateTime orderdate;

                while (!oreader.EndOfStream)
                {
                    string line = oreader.ReadLine();
                    string[] rowData = line.Split(';');

                    try
                    {
                        orderdate = DateTime.Parse(rowData[1]);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }

                    int customerid = customermap[rowData[3]];
                    string ordernumber = rowData[0];

                    if (!orders.Any(o => o.OrderNumber == ordernumber))
                    {
                        orders.Add(new Order(orderid++, ordernumber, orderdate, customerid));
                    }
                }
                return orders;
            }
        }
        public List<OrderItem> OrderItemReader(string ordersfile, List<Product> products, List<Order> orders)
        {
            List<OrderItem> orderitems = new List<OrderItem>();
            
            var ordermap = orders.ToDictionary(
                o => o.OrderNumber,
                o => o.OrderId
                );

            var productmap = products.ToDictionary(
                p => p.ProductCode,
                p => p.ProductId
                );

            using (var oreader = new StreamReader(ordersfile))
            {
                string header = oreader.ReadLine();

                int quantity;
                decimal unitprice;

                while (!oreader.EndOfStream)
                {
                    string line = oreader.ReadLine();
                    string[] rowData = line.Split(';');

                    try
                    {
                        quantity = int.Parse(rowData[6]);
                        unitprice = decimal.Parse(rowData[7]);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }

                    int order = ordermap[rowData[0]];
                    int product = productmap[rowData[5]];

                    OrderItem rendeleselem = new OrderItem(order, product, quantity, unitprice);
                    orderitems.Add(rendeleselem);
                }
                return orderitems;
            }
        }
    }
}
