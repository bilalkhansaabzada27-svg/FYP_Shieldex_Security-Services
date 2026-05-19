using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageLocationsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        MyRepository _connection = new MyRepository();
        // GET: ManageLocations

        [SessionExpireAttribute]
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            var location = _uow.UserProfileLocationsRepository.GetFromProc("UserProfileLocationsDropDown " + OrganizationID);
            return View(location);
        }
        public ActionResult Crud(int id = 0)
        {
            LocationDTO dto = new LocationDTO();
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
                dto.Phone = model.Phone;
                dto.ModifiedBy = model.ModifiedBy;
                dto.ModifiedDate = model.ModifiedDate;
                dto.Note = model.Note;
                dto.Password = model.Password;
                dto.ProfileCode = model.ProfileCode;
                dto.ProfilePhoto = model.ProfilePhoto;
                TempData["imageTemp"] = model.ProfilePhoto;
                dto.UserName = model.UserName;
                dto.UsersProfileStatus_ID = model.UsersProfileStatus_ID;
                dto.UsersProfileType_ID = model.UsersProfileType_ID;
                dto.UsersProfile_ID = model.UsersProfile_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.Account_ID = model.Account_ID;
            }
            else
            {
                // Set default to "Active" if this is a new record
                dto.UsersProfileStatus_ID = (int)SSS.Common.EnumUserStatus.Active;
            }

            BindDropDown();
            return View(dto);
        }

      
        [HttpPost]
        public string Crud(LocationDTO dto)
        {
            string result = string.Empty;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int OrganizationID = 0;
            if (dto.Organization_ID > 0)
            {
                OrganizationID = (int)dto.Organization_ID;
            }
            else
            {
                OrganizationID = CookieHandler.OrganizationId;
            }
            UsersProfile model = new UsersProfile();
            model.Address = dto.Address;
            model.City = dto.City;
            model.CreatedBy = dto.CreatedBy;
            model.CreatedDate = dto.CreatedDate;
            model.Email = dto.Email;
            model.FatherName = dto.FatherName;
            model.IsDeleted = dto.IsDeleted;
            model.MobileNumber = dto.MobileNumber;
            model.Phone = dto.Phone;
            model.Note = dto.Note;
            model.Password = dto.Password;
            model.ProfileCode = dto.ProfileCode;
            model.ProfilePhoto = dto.ProfilePhoto;
            model.UserName = dto.UserName;
            model.UsersProfileStatus_ID = dto.UsersProfileStatus_ID; // Use the status from the DTO

            model.UsersProfileType_ID = dto.UsersProfileType_ID;
            model.UsersProfile_ID = dto.UsersProfile_ID;
            model.Organization_ID = dto.Organization_ID;
            model.Account_ID = dto.Account_ID;
            try
            {
                if (model.UsersProfile_ID > 0)
                {
                    if (dto.ProfilePhotoPosted != null)
                    {
                        model.ProfilePhoto = UploadImage(AppConstants.UserProfile, dto.ProfilePhotoPosted);
                    }
                    else
                    {
                        model.ProfilePhoto = Convert.ToString(TempData["imageTemp"]);
                    }
                    if (dto.Account_ID == null)
                    {
                        model.Account_ID = AccountConfiguration(OrganizationID, model);
                    }
                    model.ModifiedBy = LoginUserID;
                    model.ModifiedDate = BusinessManager.DateTimeNow();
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
                    model.UsersProfileStatus_ID = dto.UsersProfileStatus_ID; // Set to the value from the form
                    model.UsersProfileType_ID = (int)EnumUserTypes.Branch;
                    var code = storeDb.BranchGenerateCode(OrganizationID).FirstOrDefault();
                    model.ProfileCode = code;
                    model.Organization_ID = OrganizationID;

                    _uow.UsersProfileRepository.Insert(model);
                    _uow.Save();
                    storeDb.spInitialConfiguration(OrganizationID, (int)model.UsersProfile_ID);
                    model.Account_ID = AccountConfiguration(OrganizationID, model);
                    _uow.UsersProfileRepository.Update(model);
                    _uow.Save();
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }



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
        public JsonResult CheckFieldPhone(string MobileNumber)
        {
            var result = _connection.CheckMobileNumberExists(MobileNumber);
            return Json(new { isFieldUsed = result.Flag, message = result.Message });
        }


        private int AccountConfiguration(int OrganizationID, UsersProfile model)
        {
            //Create Account to give permission to receive payments from clients
            ChartofAccount account = new ChartofAccount();
            var code = _connection.GetAccountCode(" ").ToString();
            account.Account_Code = code;
            account.Account_Level = 4;
            account.Account_Name = model.UserName;
            account.BranchID = (int)model.UsersProfile_ID;
            account.OrganizationID = model.Organization_ID;
            account.Account_Class = "LIABILITY";
            var head = storeDb.ChartofAccounts.Where(a => a.Account_Level == 3 & a.AccountGroupID == (int)HeadAccountsEnum.Staff
      & a.BranchID == model.UsersProfile_ID & a.OrganizationID == OrganizationID).FirstOrDefault();

            //_configurationService.GetByCondition(a => a.Config_Key == "StaffHeadAccountID").Config_Value;
            if (head != null)
            {
                account.Parent_Account_ID = head.AccountID;
                //Convert.ToInt32(config.ToString());
                account.EntryUserID = (int?)model.CreatedBy;
                storeDb.ChartofAccounts.Add(account);
                storeDb.SaveChanges();

            }
            return account.AccountID;
        }

        public ActionResult LocationsList(int id = 0)
        {
            if (id > 0)
            {
                CookieHandler.OrganizationId = id;
            }
            int OrganizationID = CookieHandler.OrganizationId;
            var organization = storeDb.UsersProfileOrganizationID(OrganizationID).FirstOrDefault();
            if (organization != null)
            {
                //Session[SessionKeyItems.SelectedOrganization] = organization.UserName;
                CookieHandler.SelectedOrganization = organization.UserName;
            }
            var location = _uow.UserProfileLocationsRepository.GetFromProc("UserProfileLocationsDropDown " + OrganizationID);
            return View(location);
        }
        public ActionResult LocationsSession(int id = 0)
        {
            if (id > 0)
            {
                CookieHandler.BranchId = id;
                var listOfBranch = storeDb.UsersProfileLocationID(id).FirstOrDefault();
                if (listOfBranch != null)
                {
                    //Session[SessionKeyItems.SelectedBranch] = listOfBranch.UserName;
                    CookieHandler.SelectedBranch = listOfBranch.UserName;
                }
            }

            return RedirectToAction("LocationsList");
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
        //private void BindDropDown()
        //{
        //    var statusList = _uow.UsersProfileStatusRepository.Get();
        //    List<SelectListItem> profileStatusList = new SelectList(statusList, "UsersProfileStatus_ID", "ProfileStatus").ToList();
        //    ViewBag.ProfileStatus = profileStatusList;
        //}


        private void BindDropDown()
        {
            var statusList = Enum.GetValues(typeof(SSS.Common.EnumUserStatus))
                                 .Cast<SSS.Common.EnumUserStatus>()
                                 .Select(e => new SelectListItem
                                 {
                                     Value = ((int)e).ToString(),
                                     Text = e.ToString()
                                 }).ToList();

            ViewBag.ProfileStatus = statusList;
            int loginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int loginUserTypeID = Convert.ToInt32(CookieHandler.LoginUserTypeID);
            if(loginUserTypeID == (int)EnumUserTypes.SuperAdmin)
            {
                var usrlisst = _connection.GetUsersProfileList().Where(m => m.UsersProfileType_ID == (int)EnumUserTypes.Organization);
                ViewBag.Companies = new SelectList(usrlisst, "UsersProfile_ID", "UserName");
            }
            else
            {
                int orgID = CookieHandler.OrganizationId;
                var usrlisst = _connection.GetUsersProfileList().Where(a=>a.UsersProfile_ID==orgID);
                ViewBag.Companies = new SelectList(usrlisst, "UsersProfile_ID", "UserName");
            }
            
        }
    }
}