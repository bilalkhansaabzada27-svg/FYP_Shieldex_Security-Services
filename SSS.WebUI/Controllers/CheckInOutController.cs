using SSS.Common;
using SSS.Common.DTO;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;

namespace SSS.WebUI.Controllers
{
    public class CheckInOutController : ApiController
    {
        MyRepository _connection = new MyRepository();
        private readonly AdminRepository _adminRepository = new AdminRepository();
        // private readonly AttendanceRepository _attendanceConnection = new AttendanceRepository();
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();
        AttendanceMasterDetailRepository _attendanceCconnection = new AttendanceMasterDetailRepository();

        [HttpPost]
        public ApiResponse SystemCheckInOut(int OrganizationId,int BranchId,int LoginUserId)
        {
            ApiResponse ar = new ApiResponse();
            #region

            AttendanceMasterDTO attMaster = new AttendanceMasterDTO();
            List<AttendanceDetailDTO> attDetails = new List<AttendanceDetailDTO>();
            DateTime todayDatetime = DateTime.Now;

            attMaster.Organization_ID = OrganizationId;
            attMaster.Branch_ID = BranchId;
            attMaster.UsersProfile_ID= LoginUserId;
            var list = _attendanceCconnection.GetGuardSchedulesByUsersProfileId(attMaster.UsersProfile_ID, todayDatetime, todayDatetime).FirstOrDefault();
            if (list == null)
            {
                ar.Content = "Please define your shift before apply attendance.";
                return ar;
            }

            else

            {               
                    attMaster.ShiftType_ID = list.ShiftTypeId;
                    attMaster.AttendanceDate = todayDatetime;
                    attMaster.CreatedDate = todayDatetime;
                    attMaster.Remarks = "Attendance Master";

                    AttendanceDetailDTO attDetail = new AttendanceDetailDTO();
                    attDetail.AttendanceStatus_ID = 1;
                    attDetail.AssignmentType_ID = list.AssignmentTypeId;
                    attDetail.Guards_ID = list.GuardId;
                    attDetail.Clients_ID = list.ClientId;
                    attDetail.Remarks = "";
                    attDetail.CashDaily = 0;
                    attDetail.CashOT = 0;
                    attDetail.RateDaily = 0;
                    attDetail.RateOT = 0;
                    attDetail.OTHours = 0;
                    attDetail.LocationIP = HttpContext.Current.Request.UserHostAddress;
                    
                    attDetail.CheckInTime = todayDatetime.ToString();
                    attDetail.HoursWorked = 0;
                    string lat = string.Empty;
                    string lon = string.Empty;
         
                    attDetail.Latitude = lat;
                    attDetail.Longitude = lon;
                    attDetails.Add(attDetail);
                    try
                    {
                        _attendanceCconnection.InsertAttendanceCheckInAndCheckOutRecords2(attMaster, attDetails);
                    }
                    catch (Exception e)
                    {

                        ar.Message = e.ToString();
                        ar.IsSuccess = false;
                    }
                    ar.Message = "You have successfully marked your attendance.";
                    ar.IsSuccess = true;
                
              

                #endregion
                return ar;
            }
        }
    }


}








//public ApiResponse SystemCheckInOut()
//{
//    ApiResponse ar = new ApiResponse();

//    try
//    {
//        int guardId = CookieHandler.Guards_ID;
//        if (guardId <= 0)
//        {
//            ar.Message = "Invalid or missing Guard ID.";
//            ar.IsSuccess = false;
//        }
//        else
//        {

//            double currentLat = 0, currentLon = 0;
//            if (System.Web.HttpContext.Current.Session["lat"] != null)
//            {
//                double.TryParse(System.Web.HttpContext.Current.Session["lat"].ToString(), out currentLat);
//                double.TryParse(System.Web.HttpContext.Current.Session["lon"].ToString(), out currentLon);
//            }

//            var clientLocation = _adminRepository.ValidateGuardAttendanceLocation(guardId);
//            if (clientLocation == null)
//            {
//                ar.Message = "No shift is assigned to this guard. Please contact the admin.";
//                ar.IsSuccess = false;
//            }
//            else
//            {
//                // Calculate distance and validate location
//                currentLat = Math.Round(currentLat, 6);
//                currentLon = Math.Round(currentLon, 6);
//                clientLocation.Latitude = Math.Round(clientLocation.Latitude, 6);
//                clientLocation.Longitude = Math.Round(clientLocation.Longitude, 6);

//                var distance = GeoHelper.CalculateDistance(
//                    (double)clientLocation.Latitude,
//                    (double)clientLocation.Longitude,
//                    currentLat,
//                    currentLon
//                );

//                var isInside = distance <= clientLocation.DistanceInMeters;

//                // Create response object
//                UserGeoLocation geoLocationInfo = new UserGeoLocation
//                {
//                    isInside = isInside,
//                    DistanceInMeters = Math.Round(distance, 2),
//                    loc = $"Your current location: {currentLat}, {currentLon}, " +
//                          $"Client location: {clientLocation.Latitude}, {clientLocation.Longitude}. " +
//                          $"Distance difference: {distance} meters."
//                };

//                ar.Content = geoLocationInfo;

//                if (isInside)
//                {
//                    ar.Message = "You are inside the valid attendance location.";
//                    ar.IsSuccess = true;
//                }
//                else
//                {
//                    ar.Message = "You are outside the valid attendance location.";
//                    ar.IsSuccess = false;
//                }
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        ar.Message = $"An error occurred: {ex.Message}";
//        ar.IsSuccess = false;
//    }

//    return ar;
//}

