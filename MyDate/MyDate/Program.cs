namespace MyDate
{
    internal class TestMyDate
    {
        static void Main(string[] args)
        {
            try
            {
                MyDate date = new MyDate(3, 8, 2023);

                Console.WriteLine("Initial Date: " + date.ToString());

                // Test NextDay method
                MyDate nextDay = date.NextDay();
                Console.WriteLine("Next Day: " + nextDay.ToString());

                // Test NextMonth method
                MyDate nextMonth = date.NextMonth();
                Console.WriteLine("Next Month: " + nextMonth.ToString());

                // Test NextYear method
                MyDate nextYear = date.NextYear();
                Console.WriteLine("Next Year: " + nextYear.ToString());

                // Test PreviousDay method
                MyDate prevDay = date.PreviousDay();
                Console.WriteLine("Previous Day: " + prevDay.ToString());

                // Test PreviousMonth method
                MyDate prevMonth = date.PreviousMonth();
                Console.WriteLine("Previous Month: " + prevMonth.ToString());

                // Test PreviousYear method
                MyDate prevYear = date.PreviousYear();
                Console.WriteLine("Previous Year: " + prevYear.ToString());

                // Test IsLeapYear method
                int year = 2024;
                bool isLeapYear = MyDate.IsLeapYear(year);
                Console.WriteLine($"{year} is a leap year: {isLeapYear}");

                // Test IsValidDate method
                int testYear = 2022;
                int testMonth = 2;
                int testDay = 29;
                bool isValidDate = MyDate.IsValidDate(testYear, testMonth, testDay);
                Console.WriteLine($"{testDay}/{testMonth}/{testYear} is a valid date: {isValidDate}");

                // Test GetDayOfWeek method
                int dayOfWeek = MyDate.GetDayOfWeek(3, 8, 2023);
                Console.WriteLine($"Day of week for 3/8/2023 is: {dayOfWeek} ({MyDate.DAYS[dayOfWeek]})");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}