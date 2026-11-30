namespace ConsoleAppForPractice
{
    public static class ExtensionMethods
    {
        public static int Square(this int number)
        {
            return number * number;
        }

        public static string ToUpperCase(this string input)
        {
            return input.ToUpper();
        }
    }
}
