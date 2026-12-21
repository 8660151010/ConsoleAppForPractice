namespace ConsoleAppForPractice
{
    public static class NumberMatchingFromTwoArray
    {
        public static void Display()
        {
            int[] arr1 = { 1, 2, 3, 4, 5, 6 };
            int[] arr2 = { 2, 3, 8, 9, 0 };

            //First approach using Intersect method
            var matching = arr1.Intersect(arr2);

            Console.WriteLine("Matching numbers:");

            foreach (int num in matching)
            {
                Console.WriteLine(num);
            }

            //Second approach using LINQ query syntax
            var result = arr1.Where(x => arr2.Contains(x));

            Console.WriteLine("Numbers in arr1 that are also in arr2:");

            foreach (var num in result)
            {
                Console.WriteLine(num);
            }

            //Third approach using LINQ query syntax with from and where clauses
            var result2 = from x in arr1
                         where arr2.Contains(x)
                         select x;

            Console.WriteLine("Numbers in arr1 that are also in arr2 (using LINQ query syntax):");

            foreach (var num in result2)
            {
                Console.WriteLine(num);
            }

        }
    }
}
