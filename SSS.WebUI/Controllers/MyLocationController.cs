using SSS.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SSS.WebUI.Controllers.MyLocationController;

namespace SSS.WebUI.Controllers
{
    public class MyLocationController : Controller
    {
        // GET: MyLocation
        public ActionResult Index()
        {
            return View();
        }

        public class Location
        {
            public int LocationID { get; set; }
            public string LocationName { get; set; }
            public decimal Latitude { get; set; }
            public decimal Longitude { get; set; }
        }

        public class UserLocation
        {
            public int UserID { get; set; }
            public int LocationID { get; set; }
        }

        public ActionResult CheckUserLocation(int userId, double currentLat, double currentLon)
        {
            //  var location = _userRepository.GetUserLocation(userId);
            Location location = new Location();
            if (location == null)
            {
                return Json(new { status = "error", message = "User location not found" }, JsonRequestBehavior.AllowGet);
            }

            var distance = GeoHelper.CalculateDistance((double)location.Latitude, (double)location.Longitude, currentLat, currentLon);
            var isInside = distance <= 1; // Check if within 1 km

            return Json(new { status = "success", isInside }, JsonRequestBehavior.AllowGet);
        }

    }


}
