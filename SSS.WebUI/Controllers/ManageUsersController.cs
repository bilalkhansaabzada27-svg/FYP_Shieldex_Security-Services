using SSS.Common;
using SSS.Common.DTO;
using SSS.WebUI.Security;
using SSS.EF;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageUsersController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        // GET: ManageUsers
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
            var users = _uow.UserProfileEmployeeListRepository.GetFromProc("UserProfileEmployeeList " + OrganizationID +","+BranchID);
            return View(users);
        }
        public ActionResult Crud(int id = 0)
        {
            UserDTO dto = new UserDTO();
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
                dto.UsersProfileType_ID = model.UsersProfileType_ID;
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
            model.UsersProfileType_ID = dto.UsersProfileType_ID;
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
                    model.UsersProfileType_ID = (int)EnumUserTypes.Employee;
                    var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                    var prefix = "EM-" + branch.ProfileCode;
                    model.ProfileCode = storeDb.UserProfileGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    _uow.UsersProfileRepository.Insert(model);
                    _uow.Save();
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
                dto.UsersProfileType_ID = model.UsersProfileType_ID;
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
            model.UsersProfileType_ID = dto.UsersProfileType_ID;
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
                
            return RedirectToAction("Index","ManageDashboard");
        }
        private void BindDropDown()
        {
            var statusList = _uow.UsersProfileStatusRepository.Get();
            List<SelectListItem> profileStatusList = new SelectList(statusList, "UsersProfileStatus_ID", "ProfileStatus").ToList();
            ViewBag.ProfileStatus = profileStatusList;
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var gender = new SelectList(_lookUpRepository.GetGender(), "Title", "Title").ToList();
            ViewBag.Genders = gender;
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