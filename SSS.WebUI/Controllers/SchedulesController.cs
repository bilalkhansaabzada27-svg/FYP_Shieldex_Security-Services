using Microsoft.Ajax.Utilities;
using SSS.Common;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class SchedulesController : ApiController
    {
        MyRepository _connection = new MyRepository();
        AttendanceMasterDetailRepository _guardsRepo = new AttendanceMasterDetailRepository();
        [HttpGet]
        public ApiResponse GuardSchedules(int GuardId)
        {
            ApiResponse ar = new ApiResponse();
            #region API Logic
            {
                List<ScheduleDetailGuardAndClientDTO> schedualList = new List<ScheduleDetailGuardAndClientDTO>();

             
                schedualList = _guardsRepo.GetScheduleDetailGuardAndClient2(GuardId);

                schedualList = schedualList.DistinctBy(w => w.GuardShift).ToList();// it was showing duplicate rcords
                
                if(schedualList.Count <= 0)
                {

                    ar.Message = "No Schedule record found";
                    ar.IsSuccess =false;

                }
                else
                {
                    ar.Content = schedualList;
                    ar.IsSuccess = true;
                }

            }

            #endregion
            return ar;
        }
    }
}





