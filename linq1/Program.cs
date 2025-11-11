namespace linq1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerators.GetProducts();
            var customers = ListGenerators.GetCustomers();
            #region 1. Find all products that are out of stock
            var outOfStock = from p in products
                             where p.UnitsInStock == 0
                             select p;
            #endregion

            #region 2. Find all products that are in stock and cost more than 3.00 per unit
            var inStockExpensive = from p in products
                                   where p.UnitsInStock > 0 && p.UnitPrice > 3.00M
                                   select p;
            #endregion

            #region 3. Returns digits whose name is shorter than their value
            string[] digitsArr1 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var digits = from d in digitsArr1.Select((name, index) => new { name, index })
                         where d.name.Length < d.index
                         select d.name;
            #endregion


            // --------------------------
            // LINQ - Ordering Operators
            // --------------------------

            #region 1. Sort a list of products by name
            var sortedByName = from p in products
                               orderby p.ProductName
                               select p;
            #endregion

            #region 2. Case-insensitive sort of words in an array
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = from w in Arr
                              orderby w.ToLower()
                              select w;
            #endregion

            #region 3. Sort products by units in stock from highest to lowest
            var sortedByStock = from p in products
                                orderby p.UnitsInStock descending
                                select p;
            #endregion

            #region 4. Sort digits by length, then alphabetically
            string[] digitsArr2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var sortedDigits = from d in digitsArr2
                               orderby d.Length, d
                               select d;
            #endregion

            #region 5. Sort words by length, then case-insensitive
            string[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords2 = from w in Arr2
                               orderby w.Length, w.ToLower()
                               select w;
            #endregion

            #region 6. Sort products by category, then price (descending)
            var sortedProducts = from p in products
                                 orderby p.Category, p.UnitPrice descending
                                 select p;
            #endregion

            #region 7. Sort by word length, then case-insensitive descending
            string[] Arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedDesc = from w in Arr3
                             orderby w.Length, w.ToLower() descending
                             select w;
            #endregion

            #region 8. Digits whose second letter is 'i', reversed order
            string[] digitsArr3 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var reversedDigits = (from d in digitsArr3
                                  where d.Length > 1 && d[1] == 'i'
                                  select d).Reverse();
            #endregion


            // --------------------------
            // LINQ - Transformation Operators
            // --------------------------

            #region 1. Return just the names of products
            var productNames = from p in products
                               select p.ProductName;
            #endregion

            #region 2. Uppercase and lowercase versions (Anonymous Types)
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var wordCases = from w in words
                            select new { Upper = w.ToUpper(), Lower = w.ToLower() };
            #endregion

            #region 3. Select product properties, rename UnitPrice → Price
            var productInfo = from p in products
                              select new { p.ProductName, p.Category, Price = p.UnitPrice };
            #endregion

            #region 4. Determine if value matches position
            int[] ArrInt = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var matches = from num in ArrInt.Select((value, index) => new { value, index })
                          where num.value == num.index
                          select num;
            #endregion

            #region 5. Pairs of numbersA < numbersB
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var pairs = from a in numbersA
                        from b in numbersB
                        where a < b
                        select new { a, b };
            #endregion

            #region 6. Orders where total < 500
            var cheapOrders = from c in customers
                              from o in c.Orders
                              where o.Total < 500.00M
                              select new { c.CustomerID, o.OrderID, o.Total };
            #endregion

            #region 7. Orders made in 1998 or later
            var recentOrders = from c in customers
                               from o in c.Orders
                               where o.OrderDate >= new DateTime(1998, 1, 1)
                               select new { c.CustomerID, o.OrderID, o.OrderDate };
            #endregion
        }
    }
}