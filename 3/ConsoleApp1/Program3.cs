namespace ConsoleApp1
{

    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Enter name: ");
            var name = Console.ReadLine();

            Console.WriteLine($"Enter your grade: ");
            var grade = int.Parse(Console.ReadLine());

            var filePath = "students.txt";

            var writer = new StreamWriter(filePath, true);

            using (writer)
            {
                writer.Write($"{name}, {grade}");
            }
        }
    }}
