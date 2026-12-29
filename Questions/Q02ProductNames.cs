using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q02 - Product names only
    public static class Q02ProductNames
    {
        public static void Run()
        {
            var names = Source.ProductList.Select(p => p.ProductName).ToList();

            foreach (var name in names)
                Console.WriteLine(name);
        }
    }
    #endregion
}
