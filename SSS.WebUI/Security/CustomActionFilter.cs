using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.EF;
using SSS.Common;

namespace SSS.WebUI.Security
{
    public class CustomActionFilter : ActionFilterAttribute, IActionFilter
    {
        void IActionFilter.OnActionExecuted(ActionExecutedContext filterContext)
        {
            using (SSS_DBEntities storeDb = new SSS_DBEntities())
            {
                long userId = 0;
                int branchId = 0;
                int orgId = 0;
                if(System.Web.HttpContext.Current.Session[SessionKeyItems.LoginUserID] != null)
                {
                    userId = Convert.ToInt64(System.Web.HttpContext.Current.Session[SessionKeyItems.LoginUserID]);
                }
                if (System.Web.HttpContext.Current.Session[SessionKeyItems.BranchID] != null)
                {
                    branchId = Convert.ToInt32(System.Web.HttpContext.Current.Session[SessionKeyItems.BranchID]);
                }
                if (System.Web.HttpContext.Current.Session[SessionKeyItems.OrganizationID] != null)
                {
                    orgId = Convert.ToInt32(System.Web.HttpContext.Current.Session[SessionKeyItems.OrganizationID]);
                }

                ActivityLog log = new ActivityLog()
                {
                    ExecutionPath =BusinessManager.FullyQualifiedApplicationPath() + filterContext.ActionDescriptor.ControllerDescriptor.ControllerName + "/"+ string.Concat(filterContext.ActionDescriptor.ActionName),
                    OtherDetails ="IP: "+ filterContext.HttpContext.Request.UserHostAddress,
                    CreatedDate = filterContext.HttpContext.Timestamp,
                    CurrentLoggedInUser_ID= userId,
                    Branch_ID = branchId,
                    Organization_ID = orgId,
                    Opertaion = "Track"
            };
                string ac = string.Concat(filterContext.ActionDescriptor.ActionName);
                if (ActitivityLogSettings.EnableActivityFor.Contains(ac))
                {
                    storeDb.ActivityLogs.Add(log);
                    storeDb.SaveChanges();
                }
                OnActionExecuted(filterContext);
            }
        }
    }
}