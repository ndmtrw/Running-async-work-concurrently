using System;
using System.IO;
using System.Threading.Tasks;

namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            string monday = Path.Combine(AppContext.BaseDirectory, "monday.txt");
            string tuesday = Path.Combine(AppContext.BaseDirectory, "tuesday.txt");
            string wednesday = Path.Combine(AppContext.BaseDirectory, "wednesday.txt");

            Task firstWrite = File.WriteAllTextAsync(monday, "Math, Programming");
            Task secondWrite = File.WriteAllTextAsync(tuesday, "English, History");
            Task thirdWrite = File.WriteAllTextAsync(wednesday, "PE, Physics");
            await Task.WhenAll(firstWrite, secondWrite, thirdWrite);
            Console.WriteLine("3 files saved.");

            Task<string> firstRead = File.ReadAllTextAsync(monday);
            Task<string> secondRead = File.ReadAllTextAsync(tuesday);
            Task<string> thirdRead = File.ReadAllTextAsync(wednesday);
            string[] days = await Task.WhenAll(firstRead, secondRead, thirdRead);
            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}
