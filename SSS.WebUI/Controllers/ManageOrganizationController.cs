using SSS.Common.DTO;
using SSS.EF;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using SSS.WebUI.Security;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Common;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageOrganizationController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        // GET: ManageOrganization
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            var organization = _uow.UsersProfileOrganizationRepository.GetFromProc("UsersProfileOrganizationDropDown");
            return View(organization);
        }
        public ActionResult Crud(int id = 0)
        {
            OrganizationDTO dto = new OrganizationDTO();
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
            }
            return View(dto);
        }
        [HttpPost]
        [ValidateInput(false)]
        public string Crud(OrganizationDTO dto)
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
            try
            {
                if (model.UsersProfile_ID > 0)
                {
                    model.ModifiedBy = LoginUserID;
                    model.ModifiedDate = BusinessManager.DateTimeNow();
                    _uow.UsersProfileRepository.Update(model);
                }
                else
                {
                    model.CreatedBy = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    model.IsDeleted = false;
                    model.UsersProfileStatus_ID = (int)EnumUserStatus.Active;
                    model.UsersProfileType_ID = (int)EnumUserTypes.Organization;
                    var code = storeDb.OrganizationGenerateCode("ORG").FirstOrDefault();
                    model.ProfileCode = code;
                    _uow.UsersProfileRepository.Insert(model);
                }
                _uow.Save();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        public ActionResult OrganizationList()
        {
            var organization = _uow.UsersProfileOrganizationRepository.GetFromProc("UsersProfileOrganizationDropDown");
            return View(organization);
        }
    }
}