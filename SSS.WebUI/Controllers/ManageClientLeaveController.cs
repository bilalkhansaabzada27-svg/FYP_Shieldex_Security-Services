using SSS.Common;
using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageClientLeaveController : Controller
    {
        // GET: ManageClientLeave
        MyRepository _connection = new MyRepository();

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            //int LoginUserID =0 ;

            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            var client = _connection.GetClientLeaveList(LoginUserID).ToList();
            return View(client);
        }

    }
}