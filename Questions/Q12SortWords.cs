namespace LINQ.Questions
{
    #region Q12 - Sort by length, then case-insensitive
    public static class Q12SortWords
    {
        public static void Run()
        {
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var words = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in words)
                Console.WriteLine(word);
        }
    }
    #endregion
}
