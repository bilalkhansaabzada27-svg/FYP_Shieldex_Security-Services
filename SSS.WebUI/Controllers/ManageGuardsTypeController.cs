using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageGuardsTypeController : Controller
    {
        // GET: GuardsType
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetGuardsTypelist().ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {

            if (id > 0)
            {
                var obj = _connection.GetGuardsTypelist().Where(a => a.GuardsType_ID == id).FirstOrDefault();

                return View(obj);
            }
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(GuardsType guardsType)
        {


            if (guardsType.GuardsType_ID > 0)
            {
                _connection.UpdateGuardsType(guardsType);
            }
            else
            {
                _connection.InsertGuardsType(guardsType);
            }

            return RedirectToAction("Index");




        }
    }
}