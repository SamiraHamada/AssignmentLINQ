using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q11 - Position number alongside ProductName
    public static class Q11PositionAlongsideName
    {
        public static void Run()
        {
            var result = Source.ProductList.Select((p, index) => new { Position = index + 1, p.ProductName });

            foreach (var item in result)
                Console.WriteLine(item);
        }
    }
    #endregion
}
