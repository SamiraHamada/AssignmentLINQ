using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q05 - In stock Condiments products
    public static class Q05CondimentsInStock
    {
        public static void Run()
        {
            var products = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Spices & Condiments");

            foreach (var product in products)
                Console.WriteLine(product);
        }
    }
    #endregion
}
