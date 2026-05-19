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
    public class ManageTaskStatusController : Controller
    {
        MyRepository _connection = new MyRepository();
        // GET: ManageTaskStatus
        public ActionResult Index()
        {
            var list = _connection.GetTaskStatusesList();
            return View(list);
        }

        public ActionResult Create(int id =0)
        {
            if (id > 0)
            {
                var list = _connection.GetTaskStatusesList().Where(a => a.TaskStatusID ==id).FirstOrDefault();
                return View(list);
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(TaskStatus taskStatus)
        {
            if(taskStatus.TaskStatusID > 0)
            {
                _connection.UpdateTaskStatus(taskStatus);
            }
            else
            {
                _connection.InsertTaskStatus(taskStatus);
            }
            return RedirectToAction("Index");
        }
    }
}