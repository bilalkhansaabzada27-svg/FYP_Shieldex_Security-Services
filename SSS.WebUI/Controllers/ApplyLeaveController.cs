using SSS.Common;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;
using static SSS.WebUI.Controllers.LoginController;


namespace SSS.WebUI.Controllers
{
    public class ApplyLeaveController : ApiController
    {
        private readonly MyRepository _connection = new MyRepository();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();


        [HttpGet]
        public ApiResponse GetGuardsLeaves(int OrganizationId, int BranchId, int UsersProfileId)
        {
            ApiResponse ar = new ApiResponse();
            if (OrganizationId > 0 && BranchId > 0 && UsersProfileId > 0)
            {

                var obj = _GuardsRepo.GetGuardBookedLeaves(OrganizationId, BranchId, UsersProfileId);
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
        public ApiResponse LeaveRequest([FromBody] LeaveRequestObj request)
        {
            ApiResponse ar = new ApiResponse();

            var scheldedetails = _connection.ScheduleDetailsByScheduleDetailId(request.ScheduleDetailId);
            if (scheldedetails != null)
            {
                GuardLeaveV1DTO dto = new GuardLeaveV1DTO();

                dto.Guards_ID = request.Guards_ID;
                dto.leave_type_id = request.leave_type_id;
                dto.UsersProfile_ID = request.UsersProfile_ID;

                dto.CreatedBy = request.UsersProfile_ID; ;


                dto.Organization_ID = scheldedetails.OrganizationID;
                dto.Branch_ID = scheldedetails.BranchID;
                dto.ClientLocation_ID = scheldedetails.ClientsLocationId;
                dto.ClientLocation_ShfitId = scheldedetails.ClientsLocationShiftType_ID;
                DateTime fromDate = Convert.ToDateTime(request.FromDate);
                DateTime toDate = Convert.ToDateTime(request.ToDate);

                dto.FromDate = fromDate.ToString();
                dto.ToDate = toDate.ToString();
                // Calculate the difference
                TimeSpan dateDifference = toDate.Subtract(fromDate);

                // Get the number of days

                int numberOfDays = dateDifference.Days + 1;

                dto.WorkingDays = numberOfDays;

                dto.ClinetID = scheldedetails.ClientId;
                dto.LeaveStatusId = 1;
                dto.leave_type_id = request.leave_type_id;
                dto.ReasonOfLeave = request.ReasonOfLeave;
                dto.CreatedDate = DateTime.Now;
                try
                {
                   
                    ar.Content = _connection.InsertGuardsLeave(dto);
                    ar.Message = "Leave applied successfully";
                }
                catch (Exception ex)
                {
                    ar.Message = ex.Message;
                }
            }
            else
            {
                ar.Message = "Schedule detail is not valid";

            }

            return ar;


        }

    }

    public class LeaveRequestObj
    {
        public int ScheduleDetailId { get; set; }

        public long UsersProfile_ID { get; set; }

        public long Guards_ID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string ReasonOfLeave { get; set; }    
      
        public int leave_type_id { get; set; }
        public int WorkingDays { get; set; }
    }
}
