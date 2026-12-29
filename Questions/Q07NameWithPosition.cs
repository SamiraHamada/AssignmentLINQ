using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q07 - Product name with 1-based position
    public static class Q07NameWithPosition
    {
        public static void Run()
        {
            var result = Source.ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var line in result)
                Console.WriteLine(line);
        }
    }
    #endregion
}
