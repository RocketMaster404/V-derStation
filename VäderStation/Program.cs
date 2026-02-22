namespace VäderStation
{
    internal class Program
    {
        static void Main(string[] args)
        {
     
            Console.WriteLine("Ange din stad: ");
            string city = Console.ReadLine();
            Console.Clear();
            DbManager.GetWeatherByCity(city);

        }
    }
}
