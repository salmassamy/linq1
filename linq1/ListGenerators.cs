using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace linq1
{
    public static class ListGenerators
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
        {
            new Product { ProductName = "Apple", Category = "Fruits", UnitPrice = 5.0M, UnitsInStock = 10 },
            new Product { ProductName = "Banana", Category = "Fruits", UnitPrice = 2.5M, UnitsInStock = 0 },
            new Product { ProductName = "Carrot", Category = "Vegetables", UnitPrice = 3.2M, UnitsInStock = 5 },
        };
        }

        public static List<Customer> GetCustomers()
        {
            return new List<Customer>
        {
            new Customer
            {
                CustomerID = "C001",
                Orders = new List<Order>
                {
                    new Order { OrderID = 1, OrderDate = new DateTime(1998, 5, 1), Total = 250M },
                    new Order { OrderID = 2, OrderDate = new DateTime(2000, 3, 15), Total = 600M }
                }
            }
        };
        }
    }

    public class Product
    {
        public string? ProductName { get; set; }
        public string ? Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Customer
    {
        public string ? CustomerID { get; set; }
        public List<Order> Orders { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
    }

}
