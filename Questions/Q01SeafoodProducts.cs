using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q01 - Seafood products (name and price)
    public static class Q01SeafoodProducts
    {
        public static void Run()
        {
            var products = Source.ProductList.Where(p => p.Category == "Seafood");

            foreach (var product in products)
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
        }
    }
    #endregion
}
