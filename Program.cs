namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"外層 for: i={i}");
                int j = 0;
                while (j < 2 + i)
                {
                    Console.WriteLine($"內層 while: j={j}");
                    j++;
                }
            }
        }
    }
}
