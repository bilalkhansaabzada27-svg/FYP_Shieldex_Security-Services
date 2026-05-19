using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common
{
    public static class GeoHelper
    {
        public static UserGeoLocation GetUserLocation()
        {
            UserGeoLocation c = new UserGeoLocation();
            //string c = "";
            string ipAddress = GetUserIpAddress();


            string apiUrl = "https://ipinfo.io/" + ipAddress + "/json";

            using (WebClient client = new WebClient())
            {
                try
                {
                    var myJsonResponse = client.DownloadString(apiUrl);
                    var myDeserializedClass = Newtonsoft.Json.JsonConvert.DeserializeObject<UserGeoLocation>(myJsonResponse);
                    if (myDeserializedClass != null)
                    {
                        c = myDeserializedClass;
                    }
                    // Console.WriteLine(jsonResponse);
                }
                catch (WebException ex)
                {
                    c.Message = ex.Message;
                }
            }
            return c;
        }

        public static string GetUserIpAddress()
        {
            using (WebClient client = new WebClient())
            {
                string ipAddress = client.DownloadString("https://api.ipify.org");
                return ipAddress;
            }
        }

        public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {

          


            var R = 6371; // Radius of the earth in km
            var dLat = DegreesToRadians(lat2 - lat1);
            var dLon = DegreesToRadians(lon2 - lon1);
            var a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            var distance = R * c; // Distance in km
           // distance = distance * 1000;// distance in mters
            return distance;
        }

        private static double DegreesToRadians(double deg)
        {
            return deg * (Math.PI / 180);
        }
    }

}
