using System;
using System.Globalization;
using System.IO;
using AgeCalculatorLib;
using Newtonsoft.Json;

namespace AgeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("           AGE CALCULATOR");
            Console.WriteLine("=========================================");
            Console.Write("Enter your Date of Birth (mm/dd/yyyy): ");
            string input = Console.ReadLine();

            DateTime dob;
            bool isValid = DateTime.TryParseExact(
                input, "MM/dd/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dob);

            if (!isValid || dob.Date > DateTime.Today)
            {
                Console.WriteLine();
                Console.WriteLine("Invalid date. Use mm/dd/yyyy and ensure it's not in the future.");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                return;
            }

            // Dependency #1: custom class library
            AgeService service = new AgeService();
            AgeResult result = service.Calculate(dob, DateTime.Today);

            Console.WriteLine();
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine($"Date of Birth       : {result.DateOfBirth:MM/dd/yyyy}");
            Console.WriteLine($"Current Age         : {result.AgeInYears} years old");
            Console.WriteLine(result.DaysUntilNextBirthday == 0
                ? "Days Until Birthday : Today is your birthday! 🎉"
                : $"Days Until Birthday : {result.DaysUntilNextBirthday} day(s)");
            Console.WriteLine("-----------------------------------------");

            // Dependency #2: Newtonsoft.Json — export result to a log file
            string appDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AgeCalculator");
            Directory.CreateDirectory(appDataFolder); // ensures folder exists, no-op if it already does

            string logPath = Path.Combine(appDataFolder, "age_log.json");
            string json = JsonConvert.SerializeObject(result, Formatting.Indented);
            File.WriteAllText(logPath, json);
            Console.WriteLine();
            Console.WriteLine($"Result saved to: {logPath}");

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}