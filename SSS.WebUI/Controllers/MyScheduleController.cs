using Microsoft.Ajax.Utilities;
using SSS.Common;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class MyScheduleController : ApiController
    {
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();

        [HttpGet]
        public ApiResponse PasswordReset(int OrganizationID, int BranchID,int UserTypeId, long Guards_ID, long UserProfile_Id)
        {
            ApiResponse ar = new ApiResponse();


            //List<ScheduleDetailGuardAndClientDTO> schedualList = new List<ScheduleDetailGuardAndClientDTO>();
            //if (Guards_ID>0)
            //{                         
               

            //    schedualList = _GuardsRepo.GetScheduleDetailGuardAndClient2(OrganizationID, BranchID, Guards_ID, UserProfile_Id);
            //    schedualList = schedualList.DistinctBy(w => w.GuardShift).ToList();// it was showing duplicate rcords
            //}
            //else
            //{
            //    ar.Message = "Please provide all paramters";
            //}
           
        


            return ar;
        }

        // Define the request model
        public class ForgetRequest
        {
            public string Email { get; set; }

        }
    }
}
