namespace LAB06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomDate date1 = new CustomDate(2025, 10, 15);
            CustomDate date2 = new CustomDate(2025);

            Console.WriteLine("Исходные даты:");
            Console.WriteLine(date1);
            Console.WriteLine(date2);

            CustomDate date3 = date1 + 20;

            Console.WriteLine("\nПосле добавления 20 дней:");
            Console.WriteLine(date3);

            CustomDate date4 = date1 - 10;

            Console.WriteLine("\nПосле вычитания 10 дней:");
            Console.WriteLine(date4);

            int difference = date3 - date1;

            Console.WriteLine("\nРазница между датами:");
            Console.WriteLine(difference + " дней");

            CustomDate date5 = new CustomDate(2024, 2, 28);
            CustomDate date6 = date5 + 1;

            Console.WriteLine("\nПроверка високосного года:");
            Console.WriteLine(date6);
        }
    }
}
