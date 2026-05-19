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
    public class ManageTaskTypeController : Controller
    {
        MyRepository _connection = new MyRepository();
        // GET: ManageTaskType
        public ActionResult Index()
        {
            var list = _connection.GetTaskTypesList();
            return View(list);

        }
        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var lst = _connection.GetTaskTypesList().Where(a => a.ID == id).FirstOrDefault();
                return View(lst);
            }
            return View();
        }
        
        [HttpPost]
        public ActionResult Create(TaskType taskType)
        {
            

            if (taskType.ID > 0)
            {
                _connection.UpdateTaskType(taskType);
            }
            else
            {
                _connection.InsertTaskType(taskType);
            }
            return RedirectToAction("Index");
        }
    }
}