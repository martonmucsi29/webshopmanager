using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop.DTO;
using WebShop.Logic;

namespace WebShop.Console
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



            System.Console.WriteLine("========================================= \r\n           WEBSHOP MANAGER \r\n========================================= \r\n1. CSV-adatok importálása \r\n2. Kimutatások \r\n0. Kilépés \r\nVálassz műveletet:");
            int muvelet = int.Parse(System.Console.ReadLine());
            if (muvelet == 1)
            {
                try
                {
                    DatabaseService.DBConnection(Categories, Products, Customers, Orders, OrderItems);
                    System.Console.WriteLine($"========================================= \r\n             IMPORT EREDMENY \r\n========================================= \r\nTermekek szama:                 {Products.Count} \r\nKategoriak szama:                {Categories.Count} \r\nVasarlok szama:                  {Customers.Count} \r\nRendelesek szama:               {Orders.Count} \r\nRendelesi tetelek szama:        {OrderItems.Count}\r\n ----------------------------------------- \r\nAdatbazisba mentes: SIKERES \r\n----------------------------------------- \r\nA feldolgozas befejezodott! \r\nNyomj ENTER-t a folytatashoz...");
                }
                catch
                {
                    System.Console.WriteLine($"========================================= \r\n             IMPORT EREDMENY \r\n========================================= \r\nTermekek szama:                 {Products.Count} \r\nKategoriak szama:                {Categories.Count} \r\nVasarlok szama:                  {Customers.Count} \r\nRendelesek szama:               {Orders.Count} \r\nRendelesi tetelek szama:        {OrderItems.Count}\r\n ----------------------------------------- \r\nAdatbazisba mentes: SIKERTELEN \r\n----------------------------------------- \r\nA feldolgozási kiserlet befejezodott! \r\nNyomj ENTER-t a folytatashoz...");
                }
            }
            if (muvelet == 0)
            {
                Environment.Exit(0);
            }
            if(muvelet == 2)
            {
                System.Console.WriteLine("========================================= \r\n             KIMUTATASOK \r\n========================================= \r\n1. Legdragabb es legolcsobb termek \r\n2. Legnagyobb es legkisebb rendeles \r\n3. Vasarlok osszesitett vasarlasa \r\n4. Termekek rendezese es szurese \r\n5. Rendelesek keresese vasarlo alapjan \r\n6. Rendelesi statisztika \r\n0. Vissza \r\nValassz muveletet:");
                int almuvelet = int.Parse(System.Console.ReadLine());
                if(almuvelet == 1)
                {
                    System.Console.WriteLine("========================================= \r\n       TERMEKEK ARSTATISZTIKAJA \r\n========================================= ");
                    DatabaseService.ExpensiveAndCheapest();
                }
                if(almuvelet == 2)
                {
                    System.Console.WriteLine("=========================================\r\n RENDELESI STATISZTIKA\r\n=========================================");
                    DatabaseService.BiggestAndSmallest();
                }
                if (almuvelet == 3)
                {

                }
                if (almuvelet == 4)
                {

                }
                if (almuvelet == 5)
                {

                }
                if (almuvelet == 6)
                {

                }
            }
            if(muvelet > 2)
            {
                System.Console.WriteLine("A megadott végponton nem található művelet!");
            }

            //foreach (var category in Categories)
            //{
            //    Console.WriteLine($"{category.CategoryId} | {category.CategoryName}");
            //}
            //foreach (var product in Products)
            //{
            //    Console.WriteLine($"{product.ProductId} | {product.ProductCode} | {product.ProductName} | {product.Category} | {product.Unit} | {product.ListPrice}");
            //}
            //foreach (var customer in Customers)
            //{
            //    Console.WriteLine($"{customer.CustomerId} | {customer.Customername} | {customer.Email} | {customer.City}");
            //}

            //foreach(var order in Orders)
            //{
            //    Console.WriteLine($"{order.OrderId} | {order.OrderNumber} | {order.OrderDate} | {order.Customer}");
            //}
            //foreach(var orderitem in OrderItems)
            //{
            //    Console.WriteLine($"{orderitem.OrderId} | {orderitem.Product} | {orderitem.Quantity} | {orderitem.Unitprice}");
            //}
        }
    }
}
