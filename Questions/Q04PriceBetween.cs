using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q04 - UnitPrice between 10 and 30
    public static class Q04PriceBetween
    {
        public static void Run()
        {
            var products = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var product in products)
                Console.WriteLine(product);
        }
    }
    #endregion
}
