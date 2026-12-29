using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q09 - Beverages sorted by UnitsInStock descending
    public static class Q09BeveragesByStock
    {
        public static void Run()
        {
            var products = Source.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);

            foreach (var product in products)
                Console.WriteLine($"{product.ProductName} - {product.UnitsInStock}");
        }
    }
    #endregion
}
