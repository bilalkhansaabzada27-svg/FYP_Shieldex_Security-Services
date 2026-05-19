using SSS.Common.DTO;
using SSS.Common;
using SSS.EF;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Repo;
using System.IdentityModel.Metadata;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageClientSchedulingController : Controller
    {
        // GET: ManageClientScheduling

        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            //var LoginUserID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            var list = _connection.GetClientScheduledMasterAndDetailList(LoginUserID).ToList();
            return View(list);
        }

        public ActionResult Detail(long Id)
        {           
            var list = _connection.GetClientScheduledDetailList(Id).ToList();
            return View(list);
        }
    }
}