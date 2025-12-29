using ClassLibrary1;
using System.Text.Json;
namespace lab8_task1
{
    public class Program
    {
        static void Main()
        {
            var Lion = new Lion("Alex", "Madagascar", false);
            string JsonString = JsonSerializer.Serialize(Lion);
            Console.WriteLine(JsonString);
            var Desser = JsonSerializer.Deserialize<Lion>(JsonString);
            Console.WriteLine(Desser.Country);
            Console.WriteLine(Desser.Name);
        }
    }
}