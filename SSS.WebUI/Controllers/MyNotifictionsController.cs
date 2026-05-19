using SSS.Common;
using SSS.Repo;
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
    public class MyNotifictionsController : ApiController
    {
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();

        [HttpGet]
        public ApiResponse SystemNotifications(int GuardId)
        {
            ApiResponse ar = new ApiResponse();

            #region  API Logic          

            if (GuardId>0)
            {
               ar.Content = _connection.GetSystemNotification().Where(a => a.AssignedToUserId == GuardId).ToList();
            }

            else

            {
                ar.Message = "Please provide Guard Id";
            }
            #endregion


            return ar;
        }
    }
}
