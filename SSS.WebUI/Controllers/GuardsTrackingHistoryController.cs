using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class GuardsTrackingHistoryController : ApiController
    {
        private readonly MyRepository _connection = new MyRepository();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();


        [HttpGet]
        public ApiResponse GetFilteredTrackingHistory(int guardId)
        {
            ApiResponse ar = new ApiResponse();
            var getClientLocation = _connection.GetClientLocationByGuardId(guardId);

            if (getClientLocation != null)
            {

                var obj = _connection.GetFilteredTrackngHistory(getClientLocation.ClientId, getClientLocation.ClientsLocationId, guardId);

                if (obj != null)

                {
                    ar.Content = obj;
                    ar.IsSuccess = true;
                }

                else
                {
                    ar.Message = "There is no record to display.";
                }
            }
            else
            {
                ar.Message = "Please provide all required parameters.";
            }
            return ar;

        }


        [HttpPost]
        public ApiResponse TrackMyTrackingHistory([FromBody] GetGuardGeoTrackingHistory history)
        {
            ApiResponse ar = new ApiResponse();
            GetGuardGeoTrackingHistory trackingHistory = new GetGuardGeoTrackingHistory();
            if (history.GuardID > 0)
            {

                var getClientLocation = _connection.GetClientLocationByGuardId(history.GuardID);
                if (getClientLocation != null)
                {
                    trackingHistory.GuardID = history.GuardID;
                    trackingHistory.ClientID = getClientLocation.ClientId;
                    trackingHistory.ClientLocationID = getClientLocation.ClientsLocationId;
                    trackingHistory.Latitude = history.Latitude;
                    trackingHistory.Longitude = history.Longitude;
                    trackingHistory.TrackingTime = DateTime.Now;
                    trackingHistory.ActivityType = "Tracking";
                    trackingHistory.Remarks = history.Remarks;
                    int TrackingId = _connection.InsertGeoTrackingHistory(trackingHistory);
                    ar.Content = TrackingId;
                    ar.IsSuccess = true;
                }
                else
                {
                    ar.Message = "Please ensure the guard is scheduled for the current day to start tracking.";
                }
            }
            else
            {
                ar.Message = "Please provide all required parameters.";
            }
            return ar;
        }

    }
}
