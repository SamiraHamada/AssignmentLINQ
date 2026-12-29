using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q10 - Query syntax: orders placed in 1997 or later
    public static class Q10OrdersFrom1997
    {
        public static void Run()
        {
            var orders = from customer in Source.CustomerList
                         from order in customer.Orders
                         where order.OrderDate.Year >= 1997
                         select new { customer.CustomerID, order.OrderDate };

            foreach (var order in orders)
                Console.WriteLine(order);
        }
    }
    #endregion
}
