using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q08 - Category ascending, then UnitPrice descending
    public static class Q08SortByCategoryThenPrice
    {
        public static void Run()
        {
            var products = Source.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            foreach (var product in products)
                Console.WriteLine(product);
        }
    }
    #endregion
}
