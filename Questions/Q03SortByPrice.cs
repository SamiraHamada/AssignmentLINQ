using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q03 - Sort by UnitPrice ascending
    public static class Q03SortByPrice
    {
        public static void Run()
        {
            var products = Source.ProductList.OrderBy(p => p.UnitPrice);

            foreach (var product in products)
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
        }
    }
    #endregion
}
