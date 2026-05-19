using SSS.WebUI.Security;
using SSS.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Security
{
    public class SessionExpireAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext ctx = HttpContext.Current;
            //if (HttpContext.Current.Session[SessionKeyItems.LoginUserID] == null)
            if (CookieHandler.LoginUserId == 0)
            {
                //ManageCookies manageCookies = new ManageCookies();
                //if (manageCookies.GetCookies())
                //{
                //    return;
                //}
                string currentUrl = HttpContext.Current.Request.Url?.AbsolutePath;                
                HttpContext.Current.Session["ReturnUrl"] = currentUrl;
                filterContext.Result = new RedirectResult("~/Home/Logout");
                return;
            }
            base.OnActionExecuting(filterContext);
        }
      
    }
}