namespace ConsoleApp1
{

    class Program
    {
        static void Main(string[] args)
        {


            var rnd = new Random();
            int min = 1;
            int max = 100;

            var arr = new int[999];

            double grp1 = 0;
            double grp2 = 0;
            double grp3 = 0;
            double grp4 = 0;
            double grp5 = 0;
            double grp6 = 0;
            double grp7 = 0;
            double grp8 = 0;
            double grp9 = 0;
            double grp10 = 0;


            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rnd.Next(min, max);
            }

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < 10)
                {
                    grp1++;
                }
                else if (arr[i] >= 11 && arr[i] <= 20)
                {
                    grp2++;
                }
                else if (arr[i] >= 21 && arr[i] <= 30)
                {
                    grp3++;
                }
                else if (arr[i] >= 31 && arr[i] <= 40)
                {
                    grp4++;
                }
                else if (arr[i] >= 41 && arr[i] <= 50)
                {
                    grp5++;
                }
                else if (arr[i] >= 51 && arr[i] <= 60)
                {
                    grp6++;
                }
                else if (arr[i] >= 61 && arr[i] <= 70)
                {
                    grp7++;
                }
                else if (arr[i] >= 71 && arr[i] <= 80)
                {
                    grp8++;
                }
                else if (arr[i] >= 81 && arr[i] <= 90)
                {
                    grp9++;
                }
                else if (arr[i] >= 91 && arr[i] <= 100)
                {
                    grp10++;
                }

            }
            Console.WriteLine($" 1-10 group count is: {grp1}; {Math.Round((grp1 / 1000) * 100, 2)}%");
            Console.WriteLine($" 11-20 group count is: {grp2} {Math.Round((grp2 / 1000) * 100, 2)}%");
            Console.WriteLine($" 21-30 group count is: {grp3} {Math.Round((grp3 / 1000) * 100, 2)}%");
            Console.WriteLine($" 31-40 group count is: {grp4} {Math.Round((grp4 / 1000) * 100, 2)}%");
            Console.WriteLine($" 41-50 group count is: {grp5} {Math.Round((grp5 / 1000) * 100, 2)}%");
            Console.WriteLine($" 51-60 group count is: {grp6} {Math.Round((grp6 / 1000) * 100, 2)}%");
            Console.WriteLine($" 61-70 group count is: {grp7} {Math.Round((grp7 / 1000) * 100, 2)}%");
            Console.WriteLine($" 71-80 group count is: {grp8} {Math.Round((grp8 / 1000) * 100, 2)}%");
            Console.WriteLine($" 81-90 group count is: {grp9} {Math.Round((grp9 / 1000) * 100, 2)}%");
            Console.WriteLine($" 91-100 group count is: {grp10} {Math.Round((grp10 / 1000) * 100, 2)}%");

        }
    }
}
