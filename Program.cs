namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;
            using System.Collections.Generic;
            using System.Linq;

class Program
        {
            static void Main()
            {
                var products = ProductList.GetProducts();
                var customers = CustomerList.GetCustomers();
                var orders = OrderList.GetOrders();

                Console.WriteLine("1. Top 3 most expensive products:");
                var top3Expensive = products.OrderByDescending(p => p.UnitPrice).Take(3);
                foreach (var p in top3Expensive)
                    Console.WriteLine($"  {p.ProductName} - ${p.UnitPrice}");

                Console.WriteLine("\n2. Page 2 of products (page size = 5):");
                var page2 = products.Skip(5).Take(5);
                foreach (var p in page2)
                    Console.WriteLine($"  {p.ProductName} - ${p.UnitPrice}");

                Console.WriteLine("\n3. Products with price less than $25 (while ordered):");
                var priceLessThan25 = products.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
                foreach (var p in priceLessThan25)
                    Console.WriteLine($"  {p.ProductName} - ${p.UnitPrice}");

                Console.WriteLine("\n4. All Seafood products in stock?");
                bool allSeafoodInStock = products.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
                Console.WriteLine($"  {allSeafoodInStock}");

                Console.WriteLine("\n5. ID list contains 9?");
                int[] ids = { 3, 9, 13, 18 };
                bool contains9 = ids.Contains(9);
                Console.WriteLine($"  {contains9}");

                Console.WriteLine("\n6. Group products by Category (with count):");
                var categoryGroups = products.GroupBy(p => p.Category);
                foreach (var group in categoryGroups)
                    Console.WriteLine($"  {group.Key}: {group.Count()} products");

                Console.WriteLine("\n7. Group products by Category (only product names):");
                foreach (var group in categoryGroups)
                {
                    Console.WriteLine($"  {group.Key}:");
                    foreach (var p in group)
                        Console.WriteLine($"    - {p.ProductName}");
                }

                Console.WriteLine("\n8. Categories with more than 3 products:");
                var categoriesWithMoreThan3 = products.GroupBy(p => p.Category).Where(g => g.Count() > 3);
                foreach (var group in categoriesWithMoreThan3)
                    Console.WriteLine($"  {group.Key}: {group.Count()} products");

                Console.WriteLine("\n9. Group customers by Country (Query Syntax):");
                var customerGroups = from c in customers
                                     group c by c.Country into g
                                     select new
                                     {
                                         Country = g.Key,
                                         Count = g.Count(),
                                         TotalOrderValue = g.Sum(c => c.TotalOrders)
                                     };
                foreach (var g in customerGroups)
                    Console.WriteLine($"  {g.Country}: {g.Count} customers, Total Order Value: ${g.TotalOrderValue}");

                Console.WriteLine("\n10. Total units in stock across all products:");
                int totalStock = products.Sum(p => p.UnitsInStock);
                Console.WriteLine($"  {totalStock}");

                Console.WriteLine("\n11. Cheapest and most expensive product prices:");
                decimal cheapest = products.Min(p => p.UnitPrice);
                decimal mostExpensive = products.Max(p => p.UnitPrice);
                Console.WriteLine($"  Cheapest: ${cheapest}, Most Expensive: ${mostExpensive}");

                Console.WriteLine("\n12. Distinct product categories:");
                var distinctCategories = products.Select(p => p.Category).Distinct();
                foreach (var category in distinctCategories)
                    Console.WriteLine($"  {category}");

                Console.WriteLine("\n13. Product IDs in setA but not in setB:");
                int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
                int[] setB = { 3, 6, 9, 12, 15, 13 };
                var difference = setA.Except(setB);
                Console.WriteLine($"  {string.Join(", ", difference)}");

                Console.WriteLine("\n14. Countries in list1 but not in list2 (case-insensitive):");
                string[] list1 = { "Germany", "France", "UK", "Spain" };
                string[] list2 = { "france", "SPAIN", "Italy" };
                var countriesDiff = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
                Console.WriteLine($"  {string.Join(", ", countriesDiff)}");

                Console.WriteLine("\n15. Build Dictionary and retrieve product with ID = 18:");
                var productDict = products.ToDictionary(p => p.ProductID);
                if (productDict.TryGetValue(18, out Product prod18))
                    Console.WriteLine($"  Found: {prod18.ProductName} - ${prod18.UnitPrice}");

                Console.WriteLine("\n16. First product with price > $50:");
                var firstExpensive = products.First(p => p.UnitPrice > 50);
                Console.WriteLine($"  {firstExpensive.ProductName} - ${firstExpensive.UnitPrice}");

                Console.WriteLine("\n17. First product with price > $500 (returns null):");
                var firstVeryExpensive = products.FirstOrDefault(p => p.UnitPrice > 500);
                Console.WriteLine($"  {(firstVeryExpensive == null ? "null" : firstVeryExpensive.ProductName)}");

                Console.WriteLine("\n18. Multiplication table row for 7:");
                var tableRow = Enumerable.Range(1, 10).Select(i => $"{7} × {i} = {7 * i}");
                foreach (var item in tableRow)
                    Console.WriteLine($"  {item}");

                Console.WriteLine("\n19. Even numbers between 1 and 30:");
                var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
                Console.WriteLine($"  {string.Join(", ", evens)}");

                Console.WriteLine("\n20. Concatenate first 3 product names with first 3 customer company names:");
                var productNames = products.Take(3).Select(p => p.ProductName);
                var companyNames = customers.Take(3).Select(c => c.CompanyName);
                var combined = productNames.Concat(companyNames);
                foreach (var item in combined)
                    Console.WriteLine($"  {item}");

                Console.WriteLine("\n21. Pair each product with a customer (by position):");
                var paired = products.Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
                foreach (var pair in paired)
                    Console.WriteLine($"  {pair}");
            }
        }

        public static class ProductList
        {
            public static List<Product> GetProducts()
            {
                return new List<Product>
        {
            new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
            new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
            new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
            new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22, UnitsInStock = 0 },
            new Product { ProductID = 5, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25, UnitsInStock = 120 },
            new Product { ProductID = 6, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30, UnitsInStock = 15 },
            new Product { ProductID = 7, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40, UnitsInStock = 6 },
            new Product { ProductID = 8, ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97, UnitsInStock = 29 },
            new Product { ProductID = 9, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 31 },
            new Product { ProductID = 10, ProductName = "Queso Cabrales", Category = "Dairy", UnitPrice = 21, UnitsInStock = 22 },
            new Product { ProductID = 11, ProductName = "Tofu", Category = "Produce", UnitPrice = 23, UnitsInStock = 35 },
            new Product { ProductID = 12, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 },
            new Product { ProductID = 13, ProductName = "Boston Crab Meat", Category = "Seafood", UnitPrice = 18, UnitsInStock = 123 },
            new Product { ProductID = 14, ProductName = "Teatime Chocolate Biscuits", Category = "Confections", UnitPrice = 9, UnitsInStock = 25 },
            new Product { ProductID = 15, ProductName = "Singaporean Hokkien Fried Mee", Category = "Grains/Cereals", UnitPrice = 14, UnitsInStock = 26 },
            new Product { ProductID = 16, ProductName = "Gorgonzola Telino", Category = "Dairy", UnitPrice = 12, UnitsInStock = 0 },
            new Product { ProductID = 17, ProductName = "Queso Manchego La Pastora", Category = "Dairy", UnitPrice = 35, UnitsInStock = 45 },
            new Product { ProductID = 18, ProductName = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62, UnitsInStock = 10 },
            new Product { ProductID = 19, ProductName = "Pavlova", Category = "Confections", UnitPrice = 17, UnitsInStock = 29 },
            new Product { ProductID = 20, ProductName = "Sir Rodney's Marmalade", Category = "Confections", UnitPrice = 81, UnitsInStock = 40 }
        };
            }
        }

        public static class CustomerList
        {
            public static List<Customer> GetCustomers()
            {
                return new List<Customer>
        {
            new Customer { CustomerID = "ALFKI", CompanyName = "Alfreds Futterkiste", Country = "Germany", TotalOrders = 1500 },
            new Customer { CustomerID = "ANATR", CompanyName = "Ana Trujillo Emparedados", Country = "Mexico", TotalOrders = 2200 },
            new Customer { CustomerID = "ANTON", CompanyName = "Antonio Moreno Taqueria", Country = "Mexico", TotalOrders = 1800 },
            new Customer { CustomerID = "AROUT", CompanyName = "Around the Horn", Country = "UK", TotalOrders = 3100 },
            new Customer { CustomerID = "BERGS", CompanyName = "Berglunds snabbköp", Country = "Sweden", TotalOrders = 2700 },
            new Customer { CustomerID = "BLAUS", CompanyName = "Blauer See Delikatessen", Country = "Germany", TotalOrders = 1200 },
            new Customer { CustomerID = "BLONP", CompanyName = "Blondesddsl père et fils", Country = "France", TotalOrders = 1900 },
            new Customer { CustomerID = "BOLID", CompanyName = "Bólido Comidas preparadas", Country = "Spain", TotalOrders = 2500 }
        };
            }
        }

        public static class OrderList
        {
            public static List<Order> GetOrders()
            {
                return new List<Order>
        {
            new Order { OrderID = 10248, CustomerID = "VINET", OrderDate = new DateTime(1996, 7, 4), Total = 428 },
            new Order { OrderID = 10249, CustomerID = "TOMSP", OrderDate = new DateTime(1996, 7, 5), Total = 186 },
            new Order { OrderID = 10250, CustomerID = "HANAR", OrderDate = new DateTime(1996, 7, 8), Total = 152 },
            new Order { OrderID = 10251, CustomerID = "VINET", OrderDate = new DateTime(1997, 1, 15), Total = 654 },
            new Order { OrderID = 10252, CustomerID = "TOMSP", OrderDate = new DateTime(1997, 3, 20), Total = 327 },
            new Order { OrderID = 10253, CustomerID = "HANAR", OrderDate = new DateTime(1997, 5, 12), Total = 891 },
            new Order { OrderID = 10254, CustomerID = "CHOPS", OrderDate = new DateTime(1998, 2, 10), Total = 456 },
            new Order { OrderID = 10255, CustomerID = "VINET", OrderDate = new DateTime(1998, 4, 25), Total = 732 }
        };
            }
        }

        public class Product
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Category { get; set; }
            public decimal UnitPrice { get; set; }
            public int UnitsInStock { get; set; }
        }

        public class Customer
        {
            public string CustomerID { get; set; }
            public string CompanyName { get; set; }
            public string Country { get; set; }
            public decimal TotalOrders { get; set; }
        }

        public class Order
        {
            public int OrderID { get; set; }
            public string CustomerID { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal Total { get; set; }
        }
    }
    }
}
