namespace LINQ.Questions
{
    #region Q13 - Digits whose second letter is 'i', reversed
    public static class Q13DigitsWithSecondLetterI
    {
        public static void Run()
        {
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse().ToList();

            foreach (var digit in result)
                Console.WriteLine(digit);
        }
    }
    #endregion
}
