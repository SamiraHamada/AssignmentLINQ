using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q06 - Anonymous type: Name, Price, StockStatus
    public static class Q06StockStatus
    {
        public static void Run()
        {
            var result = Source.ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in result)
                Console.WriteLine(item);
        }
    }
    #endregion
}
