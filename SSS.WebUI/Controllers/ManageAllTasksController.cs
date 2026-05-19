using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class ManageAllTasksController : Controller
    {

        MyRepository _connection = new MyRepository();
        // GET: ManageAllTasks
        public ActionResult Index()
        {
            var list = _connection.GetAllTasksList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            dropdown();
            if (id > 0)
            {
                var lst = _connection.GetAllTasksList().Where(a => a.TaskID == id).FirstOrDefault();
                return View(lst);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Create(TaskDTO dto)
        {
            //int CreatedByUserId = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    CreatedByUserId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //allTasks.CreatedBy = CreatedByUserId;

            //if (allTasks.TaskID > 0)
            //{
            //    _connection.UpdateAllTasks(allTasks);
            //}
            //else
            //{
            //    _connection.InsertAllTasks(allTasks);
            //}
            //return RedirectToAction("Index");
            int CreatedByUserId = Convert.ToInt32(CookieHandler.LoginUserId);            
            AllTasks allTasks = new AllTasks();
            allTasks.ClosedBy = dto.ClosedBy;
            allTasks.ClosedDate = dto.ClosedDate;
            allTasks.ClosingNote = dto.ClosingNote;
            allTasks.CreatedBy = CreatedByUserId;
            allTasks.CreatedDate = dto.CreatedDate;
            allTasks.DeadLine = dto.DeadLine;
            allTasks.Description = dto.Description;
            allTasks.Time = dto.Time;
            allTasks.TaskStatus = dto.TaskStatus;
            allTasks.TaskTypeID = dto.TaskTypeID;

            if (allTasks.TaskID > 0)
            {
                _connection.UpdateAllTasks(allTasks);
            }
            else
            {
                int taskId = _connection.InsertAllTasks(allTasks);
                allTasks.TaskID = taskId;
            }


            TaskAssignment taskAssignment = new TaskAssignment();
            taskAssignment.TaskID = allTasks.TaskID;
            taskAssignment.Assignedby = CreatedByUserId;
            taskAssignment.Assigneto = dto.Assigneto;


            if (taskAssignment.TaskAssignments > 0)
            {
                _connection.UpdateTaskAssignments(taskAssignment);
            }
            else
            {
                _connection.InsertTaskAssignments(taskAssignment);
            }

            return RedirectToAction("Index");
        }

        public ActionResult MyTasks()
        {
            //int assignTo = 0;
            //if(Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    assignTo = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //var list = _connection.GetTaskAssignmentsList().Where(a => a.Assigneto == assignTo).ToList();
            //return View(list);
            return View();
        }

        public void dropdown()
        {
            var taskTypeList = _connection.GetTaskTypesList();
            ViewBag.taskType = new SelectList(taskTypeList, "ID", "TypeTitle");

            var taskStatusList = _connection.GetTaskStatusesList();
            ViewBag.taskStatus = new SelectList(taskStatusList, "TaskStatusID", "Title");

            //int orgId = 0;
            //if(Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    orgId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            int orgId = CookieHandler.OrganizationId;
            var usersList = _connection.GetUsersProfileList().Where(a=>a.Organization_ID==orgId).ToList();
            ViewBag.users = new SelectList(usersList, "UsersProfile_ID", "UserName");
        }
    }
}