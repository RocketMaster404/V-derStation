using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VäderStation
{
    internal class DbManager
    {
        private static readonly string _connection = @"Server=localhost\MSSQLSERVER01;Database=WeatherStationDB;Integrated Security = true;TrustServerCertificate=true";

        public static void GetWeatherByCity(string city)
        {
            var handler = new UrlHandler();
            using(SqlConnection connection = new SqlConnection(_connection))
            {
                connection.Open();
                string query = "SELECT Longitude,Latitude FROM City WHERE CityName = @Name";

                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", city);

                using (var reader = command.ExecuteReader())
                {
                    
                    if (reader.Read())
                    {
                        double lon = Convert.ToDouble(reader["Longitude"]);
                        double lat = Convert.ToDouble(reader["Latitude"]);

                        Console.WriteLine(city);
                        Console.WriteLine($"Temp: {handler.GetTempFromWeatherFile(lon,lat)} Grader");
                        
                    }
                }

            }
        }


    }
}
