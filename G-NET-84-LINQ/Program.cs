using LINQ.Models;
using static LINQ.DataSources.Source;
namespace G_NET_84_LINQ;

internal class Program
{
    static void Main()
    {
        #region 1 - Get all products from the "Seafood" category. Print each product's name and price
        var seafood = ProductList
            .Where(p => p.Category == "Seafood")
            .Select(p => new { p.ProductName, p.UnitPrice });

        foreach (var item in seafood)
            Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
        #endregion

        #region 2 - Get a list of only the product names from ProductList. Print each name
        var names = ProductList.Select(p => p.ProductName);

        foreach (var name in names)
            Console.WriteLine(name);
        #endregion

        #region 3 - Sort all products by UnitPrice (ascending). Print each product's name and price
        var sortedByPrice = ProductList
            .OrderBy(p => p.UnitPrice)
            .Select(p => new { p.ProductName, p.UnitPrice });

        foreach (var item in sortedByPrice)
            Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
        #endregion

        #region 4 - Get all products where UnitPrice is between 10 and 30
        var between10And30 = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

        foreach (var product in between10And30)
            Console.WriteLine(product);
        #endregion

        #region 5 - Get all products that are in stock (UnitsInStock > 0) and belong to the "Condiments" category
        var inStockCondiments = ProductList
            .Where(p => p.UnitsInStock > 0 && p.Category.Contains("Condiments"));

        foreach (var product in inStockCondiments)
            Console.WriteLine(product);
        #endregion

        #region 6 - Create a new anonymous type with Name, Price and StockStatus. Print the result
        var stockStatus = ProductList.Select(p => new
        {
            Name = p.ProductName,
            Price = p.UnitPrice,
            StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
        });

        foreach (var item in stockStatus)
            Console.WriteLine(item);
        #endregion

        #region 7 - Print each product's name along with its position (1-based) in the list
        var numberedProducts = ProductList.Select((p, i) => $"{i + 1}. {p.ProductName}");

        foreach (var item in numberedProducts)
            Console.WriteLine(item);
        #endregion

        #region 8 - Sort ProductList by Category ascending, then within each category, by UnitPrice descending
        var sortedByCategoryThenPrice = ProductList
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.UnitPrice);

        foreach (var product in sortedByCategoryThenPrice)
            Console.WriteLine(product);
        #endregion

        #region 9 - Get all products from the "Beverages" category, sorted by UnitsInStock descending. Print name and stock
        var beverages = ProductList
            .Where(p => p.Category == "Beverages")
            .OrderByDescending(p => p.UnitsInStock)
            .Select(p => new { p.ProductName, p.UnitsInStock });

        foreach (var item in beverages)
            Console.WriteLine($"{item.ProductName} - {item.UnitsInStock}");
        #endregion

        #region 10 - Using QUERY SYNTAX with a compound from clause, list all orders placed in 1997 or later showing CustomerID and OrderDate
        var recentOrders = from c in CustomerList
                           from o in c.Orders
                           where o.OrderDate.Year >= 1997
                           select new { c.CustomerID, o.OrderDate };

        foreach (var item in recentOrders)
            Console.WriteLine($"{item.CustomerID} - {item.OrderDate:d}");
        #endregion

        #region 11 - Show position number alongside ProductName
        var productPositions = ProductList.Select((p, i) => new { Position = i + 1, p.ProductName });

        foreach (var item in productPositions)
            Console.WriteLine($"{item.Position} - {item.ProductName}");
        #endregion

        #region 12 - Sort first by word length and then by a case-insensitive sort of the words in an array
        String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

        var sortedWords = Arr
            .OrderBy(w => w.Length)
            .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

        foreach (var word in sortedWords)
            Console.WriteLine(word);
        #endregion

        #region 13 - Create a list of all digits in the array whose second letter is 'i', reversed from the order in the original array
        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

        var digitsWithI = digits
            .Where(d => d[1] == 'i')
            .Reverse()
            .ToList();

        foreach (var digit in digitsWithI)
            Console.WriteLine(digit);
        #endregion
    }
}
