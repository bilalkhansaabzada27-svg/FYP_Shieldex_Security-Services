using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageSupervisorController : Controller
    {
        MyRepository _connection = new MyRepository();
        // GET: ManageFieldReports
        //public ActionResult FieldSupervisorReport(int id=0)
        //{
        //    var list = _connection.GetFieldSupervisorReport().Where(a=>a.FieldSupervisorReportID == id).FirstOrDefault();
        //    return View(list);
        //}
        public ActionResult FieldSupervisorReport(string ids)
        {            
            var idList = ids.Split(',').Select(int.Parse).ToList();
            
            var reportList = _connection.GetFieldSupervisorReport().Where(a => idList.Contains(a.FieldSupervisorReportID)).ToList();
            
            return View(reportList);
        }

        public ActionResult CreateFieldSupervisorReport()
        {
            return View();
        }
    }
}