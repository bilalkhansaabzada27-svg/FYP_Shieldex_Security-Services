using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class ShiftProofController : ApiController
    {
        private readonly MyRepository _connection = new MyRepository();

        [HttpGet]
        [Route("api/GuardShiftProof/GetShiftProof")]
        public ApiResponse GetShiftProofList(int Guards_ID)
        {
            ApiResponse ar = new ApiResponse();
            try
            {

                var list = _connection.GetShiftProofList().Where(a => a.GuardID == Guards_ID).ToList();
                if (!list.Any())
                {
                    ar.IsSuccess = false;
                    ar.Message = "No record found";
                    ar.Content = null;
                }
                else
                {
                    ar.IsSuccess = true;
                    ar.Content = list;
                    ar.Message = "Proof fetched successfully!";
                }

            }
            catch (Exception ex)
            {
                ar.IsSuccess = false;
                ar.Message = ex.Message;
                ar.Content = null;
            }
            return ar;
        }

        [HttpPost]
        [Route("api/GuardShiftProof/CreateShiftProof")]
        public ApiResponse CreateShiftProof()
        {
            ApiResponse ar = new ApiResponse();
            try
            {
                var httpRequest = HttpContext.Current.Request;

                // Create the object from form data
                CreateShiftProof createShiftProof = new CreateShiftProof();

                // Parse form data
                if (int.TryParse(httpRequest.Form["OrganizationID"], out int orgId))
                    createShiftProof.OrganizationID = orgId;

                if (int.TryParse(httpRequest.Form["BranchID"], out int branchId))
                    createShiftProof.BranchID = branchId;

                if (int.TryParse(httpRequest.Form["GuardID"], out int guardId))
                    createShiftProof.GuardID = guardId;

                if (decimal.TryParse(httpRequest.Form["Latitude"], out decimal lat))
                    createShiftProof.Latitude = lat;

                if (decimal.TryParse(httpRequest.Form["Longitude"], out decimal lng))
                    createShiftProof.Longitude = lng;

                // Handle file upload
                HttpPostedFile uploadedFile = null;
                if (httpRequest.Files.Count > 0)
                {
                    uploadedFile = httpRequest.Files[0];
                }

                // Validate input parameter
                if (createShiftProof.OrganizationID <= 0 || createShiftProof.BranchID <= 0)
                {
                    ar.IsSuccess = false;
                    ar.Message = "OrganizationID and BranchID are required.";
                    return ar;
                }

                var getClientLocation = _connection.GetClientLocationByGuardId(guardId);
                if (getClientLocation == null)
                {
                    ar.IsSuccess = false;
                    ar.Message = "Please assign shift first.";
                    return ar;
                }
                ShiftProof shiftProof = new ShiftProof();
                shiftProof.OrganizationID = createShiftProof.OrganizationID;
                shiftProof.BranchID = createShiftProof.BranchID;
                shiftProof.Latitude = createShiftProof.Latitude;
                shiftProof.Longitude = createShiftProof.Longitude;
                shiftProof.ShiftID = getClientLocation.ShiftId;
                shiftProof.ClientID = getClientLocation.ClientId;
                shiftProof.GuardID = createShiftProof.GuardID;

                int clientLocationShiftTypeID = 0;
                int clientIDFromLookup = 0;

                // Handle image upload
                if (uploadedFile != null)
                {
                    shiftProof.PictureURL = SaveImage(uploadedFile, AppConstants.GuardPhoto);
                }

                if (shiftProof.GuardID > 0)
                {
                    var guardShiftLocationLookup = _connection.GetGuardShiftLocationLookup(shiftProof.GuardID, shiftProof.BranchID);
                    var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                    if (clientIdforsplit != null)
                    {
                        string[] l2 = clientIdforsplit.DisplayId.Split('-');
                        clientIDFromLookup = Convert.ToInt32(l2[0]);
                        clientLocationShiftTypeID = Convert.ToInt32(l2[1]);
                        shiftProof.ClientID = clientIDFromLookup;
                        shiftProof.ShiftID = clientLocationShiftTypeID;
                    }
                }
                else
                {
                    if (_connection == null)
                    {
                        ar.IsSuccess = false;
                        ar.Message = "Database connection is not available.";
                        return ar;
                    }

                    var guardShiftLocationLookup = _connection.GetSP_ScheduleDropdown(shiftProof.BranchID, shiftProof.OrganizationID);
                    var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                    if (clientIdforsplit != null)
                    {
                        string[] l2 = clientIdforsplit.DisplayId.Split('-');
                        clientIDFromLookup = Convert.ToInt32(l2[0]);
                        clientLocationShiftTypeID = Convert.ToInt32(l2[1]);
                        shiftProof.ClientID = clientIDFromLookup;
                        shiftProof.ShiftID = clientLocationShiftTypeID;
                    }
                }

                if (shiftProof.ShiftProofID > 0)
                {
                    _connection.UpdateShiftProof(shiftProof);
                    ar.Message = "Shift proof updated successfully.";
                }
                else
                {
                    _connection.InsertShiftProof(shiftProof);
                    ar.Message = "Shift proof created successfully.";
                }

                ar.IsSuccess = true;
                ar.Content = shiftProof;
            }
            catch (Exception ex)
            {
                ar.IsSuccess = false;
                ar.Message = ex.Message;
                ar.Content = null;
            }
            return ar;
        }
        public string SaveImage(HttpPostedFile file, string folderPath)
        {
            string result = string.Empty;
            if (file != null && file.ContentLength > 0)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + Path.GetFileName(file.FileName);
                var path = Path.Combine(HttpContext.Current.Server.MapPath(folderPath), fileName);
                file.SaveAs(path);
                result = fileName;
            }
            return result;
        }
    }
}