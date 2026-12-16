namespace ConsoleAppForPractice
{
    public class SearchStringFromString
    {
        public void Find()
        {           
            Console.WriteLine("Enter the First string:");
            string str1 = Console.ReadLine();
            Console.WriteLine("Enter the 2nd String for search:");
            string str2 = Console.ReadLine();

            bool found = false;

            for (int i = 0; i <= str1.Length - str2.Length; i++)
            {
                int j;

                for (j = 0; j < str2.Length; j++)
                {
                    if (str1[i + j] != str2[j])
                    {
                        break;
                    }
                }

                if (j == str2.Length)
                {
                    found = true;
                    break;
                }
            }

            Console.WriteLine(found ? "String found" : "String not found");
        }
    }
}
