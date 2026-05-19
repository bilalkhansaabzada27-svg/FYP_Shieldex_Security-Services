using SSS.Common;
using SSS.Repo;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class MyAttendanceHistoryController : ApiController
    {
        // GET: api/MyAttendanceHistory?OrganizationId=1&BranchId=1&UsersProfileId=0

        AttendanceMasterDetailRepository _attendanceCconnection = new AttendanceMasterDetailRepository();
        [HttpGet]
        public ApiResponse Details(int OrganizationId, int BranchId, int UsersProfileId)
        {
            ApiResponse ar = new ApiResponse();
            if (OrganizationId > 0 && BranchId > 0 && UsersProfileId > 0 )
            {             

                var obj = _attendanceCconnection.GetAttendanceMastersAndDetails(OrganizationId, BranchId, UsersProfileId);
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
    }
}
