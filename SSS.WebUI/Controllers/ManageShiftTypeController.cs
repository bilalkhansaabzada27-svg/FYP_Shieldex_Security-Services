using SSS.EF;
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
    public class ManageShiftTypeController : Controller
    {
        MyRepository _connection = new MyRepository();



        // GET: ManageShiftType
        public ActionResult Index()
        {
            var shifts = _connection.GetShiftTypeList();
            return View(shifts);
        }

        [HttpGet]
        public ActionResult Create(int ShiftType_ID = 0)
        {

            if (ShiftType_ID > 0)
            {
                var obj = _connection.GetShiftTypeList().Where(a => a.ShiftType_ID == ShiftType_ID).FirstOrDefault();
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(SSS.Repo.Model.ShiftType n)
        {
           

            if (n.ShiftType_ID > 0)
            {
                 _connection.UpdateShiftType(n);

            }
            else
            {
                 _connection.InsertShiftType(n);

            }


            return RedirectToAction("Index");

        }

    }
}