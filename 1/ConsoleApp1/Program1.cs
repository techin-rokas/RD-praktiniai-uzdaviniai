namespace ConsoleApp1
{

    class Program
    {
        static void Main(string[] args)
        {

            var rnd = new Random();
            int min = -10;
            int max = 35;

            var arr = new int[29];


            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rnd.Next(min, max);
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }

            var average = Math.Round(arr.Average(), 2);
            Console.WriteLine();
            Console.WriteLine($"Average is: {average}");

            Console.WriteLine("Anomalies: ");
            for (int i = 0; i < arr.Length; i++)
            {

                if (average - arr[i] > 8 || average - arr[i] < -8)
                {
                    Console.Write($"{arr[i]} ");
                }
            }
        }
    }
}
