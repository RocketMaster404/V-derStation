using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace VäderStation
{
    internal class UrlHandler
    {


        public string SmhiUrl(double longitude, double latitude)
        {
            string longitudeString = longitude.ToString();
            string latitudeString = latitude.ToString();

            if (longitudeString.Contains(","))
            {
                longitudeString = longitudeString.Replace(",", ".");
            }
            if (latitudeString.Contains(","))
            {
                latitudeString = latitudeString.Replace(",", ".");
            }

            string url = $"https://opendata-download-metfcst.smhi.se/api/category/pmp3g/version/2/geotype/point/lon/{longitudeString}/lat/{latitudeString}/data.json";
            return url;

        }

        public string ReadWeatherFile(double longitude, double latitude)
        {
            string url = SmhiUrl(longitude, latitude);

            var UrlClient = new WebClient();

            using(Stream file = UrlClient.OpenRead(url))
            {
                using (StreamReader reader = new StreamReader(file))
                {
                    string jsonFile = reader.ReadToEnd();
                    return jsonFile;
                }
            }            
        }

        public double GetTempFromWeatherFile(double longitude, double latitude)
        {
            string json = ReadWeatherFile(longitude, latitude);
            var data = JObject.Parse(json);
            var parameters = data["timeSeries"][0]["parameters"]; //Hitta TimeSeries, första objektet, första parameter

            foreach(var parameter in parameters)
            {
                if (parameter["name"].ToString() == "t") // "t" representerar temperaturen i json filen
                {
                    return (double)parameter["values"][0];

                } 
            }

            return 99999;

        }
    }
}
