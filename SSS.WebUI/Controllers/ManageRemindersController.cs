using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageRemindersController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        // GET: ManageReminders
        public ActionResult Index(int id =0)
        {
            if (id > 0)
            {
                Session[SessionKeyItems.ReminderID] = id;
            }
            else
            {
                Session.Remove(SessionKeyItems.ReminderID);
            }
            return View();
        }
        public ActionResult Bind()
        {
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            var reminder = _uow.ReminderUserProfileRepository.GetFromProc("ReminderUserProfile " + LoginUserID);
            return View(reminder);
        }
        public ActionResult Crud(int id =0)
        {
            ReminderDTO dto = new ReminderDTO();
            dto.StartDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.EndDate = BusinessManager.DateTimeNow().Date.AddDays(2).ToString(BusinessManager.GenralDateForamt());
            dto.Amount = 0;
            if (id > 0)
            {
                var model = _uow.ReminderRepository.GetByID(id);
                dto.CreatedDate = model.CreatedDate;
                dto.EndDate = model.EndDate.ToString(BusinessManager.GenralDateForamt()); ;
                dto.EventDetail = model.EventDetail;
                dto.EventName = model.EventName;
                dto.IsDeleted = model.IsDeleted;
                dto.ProfileId = (int)model.ProfileId;
                dto.ReminderId = model.ReminderId;
                dto.ReminderStatusID = model.ReminderStatusID;
                dto.StartDate = model.StartDate.ToString(BusinessManager.GenralDateForamt());
                dto.ScannedCopy = model.ScannedCopy;
                dto.Amount = model.Amount.Value;
                TempData["imageTemp"] = model.ScannedCopy;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(ReminderDTO dto)
        {
            string result = string.Empty;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            Reminder model = new Reminder();
            model.CreatedDate = dto.CreatedDate;
            model.EndDate =Convert.ToDateTime(dto.EndDate);
            model.EventDetail = dto.EventDetail;
            model.EventName = dto.EventName;
            model.IsDeleted = dto.IsDeleted;
            model.ProfileId = dto.ProfileId;
            model.ReminderId = dto.ReminderId;
            model.ReminderStatusID = dto.ReminderStatusID;
            model.StartDate =Convert.ToDateTime(dto.StartDate);
            model.Amount = dto.Amount;
            model.ScannedCopy = dto.ScannedCopy;
            try
            {
                if (model.ReminderId > 0)
                {
                    if (dto.ScannedCopyPosted != null)
                    {
                        model.ScannedCopy = UploadImage(AppConstants.ClientFeedback, dto.ScannedCopyPosted);
                    }
                    else
                    {
                        model.ScannedCopy = Convert.ToString(TempData["imageTemp"]);
                    }
                    _uow.ReminderRepository.Update(model);
                }
                else
                {
                    if (dto.ScannedCopyPosted != null)
                    {
                        model.ScannedCopy = UploadImage(AppConstants.Reminders, dto.ScannedCopyPosted);
                    }
                    else
                    {
                        model.ScannedCopy = AppConstants.DefaultImage;
                    }
                    model.ProfileId = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    model.IsDeleted = false;
                    _uow.ReminderRepository.Insert(model);
                }
                _uow.Save();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        public string Delete(int id)
        {
            if (id >0)
            {
                _uow.ReminderRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        public ActionResult RemindersNotification()
        {
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            var reminder = _uow.ReminderUserProfileTopRepository.GetFromProc("ReminderUserProfileTop " + LoginUserID);
            reminder = reminder.Where(a => a.EndDate > BusinessManager.DateTimeNow().Date);
            return View(reminder);
        }
        public ActionResult RemindersDueNotification()
        {
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            var reminder = _uow.ReminderUserProfileTopRepository.GetFromProc("ReminderUserProfileTop " + LoginUserID);
            reminder = reminder.Where(a => a.EndDate < BusinessManager.DateTimeNow().Date);
            return View(reminder);
        }
        private void BindDropDown()
        {
            var statusList = _uow.ReminderStatusRepository.Get();
            List<SelectListItem> reminderStatusList = new SelectList(statusList, "ReminderStatusId", "ReminderStatusName").ToList();
            ViewBag.ReminderStatus = reminderStatusList;
        }
        public string UploadImage(string path, HttpPostedFileBase image)
        {
            string result = string.Empty;
            if (path != string.Empty && image != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + image.FileName;
                image.SaveAs(HttpContext.Server.MapPath(path) + fileName);
                result = fileName;
            }
            return result;
        }
    }
}