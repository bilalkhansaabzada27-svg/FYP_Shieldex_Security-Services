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
    public class ManageTaskPriorityController : Controller
    {
        MyRepository _connection = new MyRepository();
        // GET: ManageTaskPriority
        public ActionResult Index()
        {
            var list = _connection.GetTaskPrioritiesList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var lst = _connection.GetTaskPrioritiesList().Where(a => a.TaskPriorityID == id).FirstOrDefault();
                return View(lst);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Create(TaskPriority taskPriority)
        {
            if(taskPriority.TaskPriorityID > 0)
            {
                _connection.UpdateTaskPriority(taskPriority);
            }
            else
            {
                _connection.InsertTaskPriority(taskPriority);
            }
            return RedirectToAction("Index");
        }
    }
}