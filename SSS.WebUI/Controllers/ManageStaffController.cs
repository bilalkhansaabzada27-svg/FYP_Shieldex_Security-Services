using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageStaffController : Controller
    {
        // GET: ManageStaff
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        private readonly MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            //int OrganizationID = 0;
            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            var users = _connection.GetUserProfileStaffList(OrganizationID , BranchID);
            return View(users);
        }
        public ActionResult Crud(int id = 0)
        {
           UserDTO dto = new UserDTO();
           
            if (id > 0)
            {
                //var model = _uow.UsersProfileRepository.GetByID(id);
                var model = _connection.GetUsersProfileList().Where(x => x.UsersProfile_ID == id).FirstOrDefault();                
                dto.Address = model.Address;
                dto.City = model.City;
                dto.CreatedBy = model.CreatedBy;
                dto.CreatedDate = model.CreatedDate;
                dto.Email = model.Email;
                dto.FatherName = model.FatherName;
                dto.IsDeleted = model.IsDeleted;
                dto.MobileNumber = model.MobileNumber;
                dto.ModifiedBy = model.ModifiedBy;
                dto.ModifiedDate = model.ModifiedDate;
                dto.Note = model.Note;
                dto.Password = model.Password;
                dto.ProfileCode = model.ProfileCode;
                dto.ProfilePhoto = model.ProfilePhoto;
                dto.UserName = model.UserName;
                dto.UsersProfileStatus_ID = model.UsersProfileStatus_ID;
                dto.UsersProfileType_ID = 7;
                dto.UsersProfile_ID = model.UsersProfile_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.Branch_ID = model.Branch_ID;
                dto.DateOfBirth = model.DateOfBirth;
                dto.Gender = model.Gender;
                dto.Phone = model.Phone;


                TempData["imageTemp"] = model.ProfilePhoto;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(UserDTO dto)
        {
            string result = string.Empty;
            //int LoginUserID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //int OrganizationID = 0;
            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            UsersProfileV1 model = new UsersProfileV1();
            model.Address = dto.Address;
            model.City = dto.City;
            model.CreatedBy = dto.CreatedBy;
            model.CreatedDate = dto.CreatedDate;
            model.Email = dto.Email;
            model.FatherName = dto.FatherName;
            model.IsDeleted = dto.IsDeleted;
            model.MobileNumber = dto.MobileNumber;
            model.Note = dto.Note;
            model.Password = dto.Password;
            model.ProfileCode = dto.ProfileCode;
            model.ProfilePhoto = dto.ProfilePhoto;
            model.UserName = dto.UserName;
            model.UsersProfileStatus_ID = dto.UsersProfileStatus_ID;
            model.UsersProfileType_ID = 7;
            model.UsersProfile_ID = dto.UsersProfile_ID;
            model.Organization_ID = dto.Organization_ID;
            model.Branch_ID = dto.Branch_ID;
            model.DateOfBirth = dto.DateOfBirth;
            model.Gender = dto.Gender;
            model.Phone = dto.Phone;
            model.DepartmentId = dto.DepartmentId;
            try
            {
                if (model.UsersProfile_ID > 0)
                {
                    model.ModifiedBy = LoginUserID;
                    model.ModifiedDate = BusinessManager.DateTimeNow();
                    if (dto.ProfilePhotoPosted != null)
                    {
                        model.ProfilePhoto = UploadImage(AppConstants.UserProfile, dto.ProfilePhotoPosted);
                    }
                    else
                    {
                        model.ProfilePhoto = Convert.ToString(TempData["imageTemp"]);
                    }
                    _connection.UpdateUsersProfile(model);
                    _uow.Save();
                }
                else
                {
                    if (dto.ProfilePhotoPosted != null)
                    {
                        model.ProfilePhoto = UploadImage(AppConstants.UserProfile, dto.ProfilePhotoPosted);
                    }
                    else
                    {
                        model.ProfilePhoto = AppConstants.DefaultImage;
                    }
                    model.CreatedBy = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    model.IsDeleted = false;
                    model.UsersProfileStatus_ID = (int)EnumUserStatus.Active;
                    model.UsersProfileType_ID = (int)EnumUserTypes.Staff;
                    var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                    var prefix = "ST-" + branch.ProfileCode;
                    model.ProfileCode = storeDb.UserProfileGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    _connection.InsertUsersProfile(model);
                    try
                    {
                        if (dto.NotifyViaEmail)
                        {
                            sendEmailToStaff(dto);

                        }
                    }
                    catch
                    {
                        //Here u can handle your email's error
                    }
                    
                    //_uow.Save();
                    long aa = model.UsersProfile_ID;
                }

            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
       
        public ActionResult EditProfile(int id = 0)
        {
            UserDTO dto = new UserDTO();
            if (CookieHandler.LoginUserId > 0)
            {
                id = Convert.ToInt32(CookieHandler.LoginUserId);
            }
            if (id > 0)
            {
                var model = _uow.UsersProfileRepository.GetByID(id);
                dto.Address = model.Address;
                dto.City = model.City;
                dto.CreatedBy = model.CreatedBy;
                dto.CreatedDate = model.CreatedDate;
                dto.Email = model.Email;
                dto.FatherName = model.FatherName;
                dto.IsDeleted = model.IsDeleted;
                dto.MobileNumber = model.MobileNumber;
                dto.ModifiedBy = model.ModifiedBy;
                dto.ModifiedDate = model.ModifiedDate;
                dto.Note = model.Note;
                dto.Password = model.Password;
                dto.ProfileCode = model.ProfileCode;
                dto.ProfilePhoto = model.ProfilePhoto;
                dto.UserName = model.UserName;
                dto.UsersProfileStatus_ID = model.UsersProfileStatus_ID;
                dto.UsersProfileType_ID = 7;
                dto.UsersProfile_ID = model.UsersProfile_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.Branch_ID = model.Branch_ID;
                dto.DateOfBirth = model.DateOfBirth;
                dto.Gender = model.Gender;
                dto.Phone = model.Phone;
                TempData["imageTemp"] = model.ProfilePhoto;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public ActionResult EditProfile(UserDTO dto)
        {
            string result = string.Empty;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //int OrganizationID = 0;
            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            UsersProfile model = new UsersProfile();
            model.Address = dto.Address;
            model.City = dto.City;
            model.CreatedBy = dto.CreatedBy;
            model.CreatedDate = dto.CreatedDate;
            model.Email = dto.Email;
            model.FatherName = dto.FatherName;
            model.IsDeleted = dto.IsDeleted;
            model.MobileNumber = dto.MobileNumber;
            model.Note = dto.Note;
            model.Password = dto.Password;
            model.ProfileCode = dto.ProfileCode;
            model.ProfilePhoto = dto.ProfilePhoto;
            model.UserName = dto.UserName;
            model.UsersProfileStatus_ID = dto.UsersProfileStatus_ID;
            model.UsersProfileType_ID = 7;
            model.UsersProfile_ID = dto.UsersProfile_ID;
            model.Organization_ID = dto.Organization_ID;
            model.Branch_ID = dto.Branch_ID;
            model.DateOfBirth = dto.DateOfBirth;
            model.Gender = dto.Gender;
            model.Phone = dto.Phone;
            try
            {
                if (model.UsersProfile_ID > 0)
                {
                    model.ModifiedBy = LoginUserID;
                    model.ModifiedDate = BusinessManager.DateTimeNow();
                    if (dto.ProfilePhotoPosted != null)
                    {
                        model.ProfilePhoto = UploadImage(AppConstants.UserProfile, dto.ProfilePhotoPosted);
                    }
                    else
                    {
                        model.ProfilePhoto = Convert.ToString(TempData["imageTemp"]);
                    }
                    _uow.UsersProfileRepository.Update(model);
                    CookieHandler.LoginUserPhoto = model.ProfilePhoto;
                    _uow.Save();
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }

            return RedirectToAction("Index", "ManageDashboard");
        }


        //[HttpPost]
        //public JsonResult CheckField(string field, string value)
        //{
        //    bool isFieldUsed = _connection.UsersCheckIfFieldExists(field, value);
        //    return Json(new { isFieldUsed = isFieldUsed });
        //}

        [HttpPost]
        public JsonResult CheckFieldEmail(string field, string value)
        {
            bool isFieldUsed = false;
            string message = string.Empty;

            if (field.Equals("Email", StringComparison.OrdinalIgnoreCase))
            {
                var result = _connection.CheckEmailExists(value);
                isFieldUsed = result.Flag;
                message = result.Message;
            }

            // Add similar checks for other fields if needed

            return Json(new { isFieldUsed = isFieldUsed, message = message });
        }

        [HttpPost]
        public JsonResult CheckFieldPhone(string phone)
        {
            var result = _connection.CheckPhoneExists(phone);
            return Json(new { isFieldUsed = result.Flag, message = result.Message });

        }

        private void BindDropDown()
        {
            var statusList = _uow.UsersProfileStatusRepository.Get();
            List<SelectListItem> profileStatusList = new SelectList(statusList, "UsersProfileStatus_ID", "ProfileStatus").ToList();
            ViewBag.ProfileStatus = profileStatusList;
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var gender = new SelectList(_lookUpRepository.GetGender(), "Title", "Title").ToList();
            ViewBag.Genders = gender;


            var departmentList = _connection.GetDepartmentsList();
            ViewBag.DepartmentsList = new SelectList(departmentList , "Department_ID", "Name");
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
        public void sendEmailToStaff(UserDTO dto)
        {
            string CompnayName = ConfigurationManager.AppSettings["CompnayName"].ToString();

            var eo = new EmailMessageObject();
            var strmailto = dto.Email;
            eo.MailTo = strmailto.Split(",".ToCharArray());
            eo.FromEmail = "noreply@swiftexsecurity.com";
            eo.Subject = "Welcome to "+ CompnayName + "! Your Account Details Enclosed";
            String msgbody = "Dear " + dto.UserName + "," + "<br/><br/>" + "We are delighted to welcome you to our team at Shieldex Security. Your role is integral to our operations, and we are excited to have you on board." + "<br/><br/>" + "Please find your login credentials below :" + "<br/>" + "Email : " + dto.Email + "<br/>" + "Password : " + dto.Password + "<br/><br/>" + "If you have any questions or require assistance, please do not hesitate to contact us." + "<br/>" + "Once again, welcome to Swiftex. We look forward to a productive and successful journey together!" + "<br/><br/>" + "Best Regards," + "<br/>" + CompnayName + " Team";
            var strBody = msgbody;
            string formattinghtml = strBody;
            eo.Body = formattinghtml;
            BusinessManager.SendEmail(ref eo);
        }
    }
}