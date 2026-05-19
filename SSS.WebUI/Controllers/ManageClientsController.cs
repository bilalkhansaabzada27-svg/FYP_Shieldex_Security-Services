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
using SSS.Repo.AdminDTO;
using SSS.Repo;
using SSS.Repo.Model;
using System.Configuration;
using System.Data.Common;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageClientsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        MyRepository _connection = new MyRepository();
        // GET: ManageClients aa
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
            //    var client = _uow.ClientsListRepository.GetFromProc("ClientsList " + OrganizationID +","+ BranchID);
            var client = _connection.GetAllClientsList(OrganizationID, BranchID).OrderByDescending(w=>w.ClientID).ToList();
            return View(client);
        }

        public ActionResult UpdateInformation()
        {
            int id = Convert.ToInt32(CookieHandler.LoginUserId);
            var client = _connection.GetClientsList().Where(a => a.Clients_ID == id).FirstOrDefault();
            return View(client);
        }
        [HttpPost]
        public ActionResult UpdateInformation(Clients model)
        {
            int clientID = Convert.ToInt32(model.Clients_ID);
            decimal latitude = Convert.ToDecimal(model.Latitude);
            decimal longitude = Convert.ToDecimal(model.Longitude);
            string address = Convert.ToString(model.Address);
            string phone = Convert.ToString(model.Phone);
            float distance = model.DistanceInMeters;
            if (model.Clients_ID > 0)
            {
                _connection.UpdateMyInformation(clientID, latitude, longitude, distance, address, phone);
            }
            return RedirectToAction("UpdateInformation", "ManageClients");
        }



        public long CreateUerprofile(ClientsV1DTO gd)
        {
            //   UserDTO dto = new UserDTO();


            long userProfileId = 0;

            string result = string.Empty;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            UsersProfile model = new UsersProfile();
            model.Address = gd.Address;
            model.City = gd.City;
            model.CreatedBy = LoginUserID;
            model.CreatedDate = DateTime.Now;
            model.Email = gd.Email;
            model.FatherName = " ";
            model.IsDeleted = false;
            model.MobileNumber = gd.Phone;
            model.Note = "";
           model.Password = gd.Password;
          ///  model.Password = "123456";

            model.ProfileCode = "-";
            model.UserName = gd.Email;
            model.UsersProfileStatus_ID = 1;
            model.UsersProfileType_ID = 5;
            model.UsersProfile_ID = 0;
            model.Organization_ID = OrganizationID;
            model.Branch_ID = BranchID;
            model.DateOfBirth = DateTime.Now.AddDays(800);
            model.Gender = "-";
            model.Phone = gd.Phone;
            try
            {


                model.ProfilePhoto = AppConstants.DefaultImage;

                model.CreatedBy = LoginUserID;
                model.CreatedDate = BusinessManager.DateTimeNow();
                model.IsDeleted = false;
                model.UsersProfileStatus_ID = (int)EnumUserStatus.Active;
                model.UsersProfileType_ID = (int)EnumUserTypes.Client;
                var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                var prefix = "CL-" + branch.ProfileCode;
                model.ProfileCode = storeDb.UserProfileGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                model.Organization_ID = OrganizationID;
                model.Branch_ID = BranchID;
                model.UsersProfile_ID = 9;
                _uow.UsersProfileRepository.Insert(model);
                _uow.Save();
                userProfileId = model.UsersProfile_ID;


            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return userProfileId;
        }

        public ActionResult Crud(int id = 0)
        {
            ClientsV1DTO dto = new ClientsV1DTO();
            dto.IsActive = true;
            dto.IsDeleted = false;
            if (id > 0)
            {
                //var model = _uow.ClientsRepository.GetByID(id);
                var model = _connection.GetClientById(id);
                dto.AccountID = model.AccountID;
                dto.Address = model.Address;
                dto.Branch_ID = model.Branch_ID;
                dto.City = model.City;
                dto.ClientCode = model.ClientCode;
                dto.ClientsType_ID = model.ClientsType_ID;
                dto.Clients_ID = model.Clients_ID;
                dto.CNIC = model.CNIC;
                dto.Email = model.Email;
                dto.IsActive = model.IsActive;
                dto.IsDeleted = model.IsDeleted;
                dto.Organization_ID = model.Organization_ID;
                dto.Phone = model.Phone;
                dto.Title = model.Title;
                dto.CreatedBy = model.CreatedBy;
                dto.CreatedDate = model.CreatedDate;
                dto.ContactPerson = model.ContactPerson;
                dto.ContactPersonMobile = model.ContactPersonMobile;
                dto.Latitude = model.Latitude;
                dto.Longitude = model.Longitude;
                dto.ZipCode = model.ZipCode;
                dto.Country = model.Country;
                dto.State = model.State;
                dto.DistanceInMeters = model.DistanceInMeters;
                TempData["imageTemp"] = model.ClientLogo;
                dto.ClientLogo = model.ClientLogo;
        
                dto.ClientNumber = model.ClientNumber;
            }
            else
            {
                TempData["imageTemp"] = string.Empty;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(ClientsV1DTO dto)
        {
            string result = string.Empty;
            
            if (dto.PhotoPosted != null)
            {
        //        model.Photo = UploadImage(AppConstants.GuardPhoto, dto.PhotoPosted);

                dto.ClientLogo = UploadImage(AppConstants.GuardPhoto, dto.PhotoPosted);
            }
            else
            {
                dto.ClientLogo = Convert.ToString(TempData["imageTemp"]);
            }          
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            Clients model = new Clients();
            model.AccountID = dto.AccountID;
            model.Address = dto.Address;
            model.Branch_ID = dto.Branch_ID;
            model.City = dto.City;
            model.ClientCode = dto.ClientCode;
            model.ClientsType_ID = dto.ClientsType_ID;
            model.Clients_ID = dto.Clients_ID;
            model.CNIC = dto.CNIC;
            model.Email = dto.Email;
            model.IsActive = dto.IsActive;
            model.IsDeleted = dto.IsDeleted;
            model.Organization_ID = dto.Organization_ID;
            model.Phone = dto.Phone;
            model.Title = dto.Title;
            model.CreatedBy = dto.CreatedBy;
            model.CreatedDate = dto.CreatedDate;
            model.ContactPerson = dto.ContactPerson;
            model.ContactPersonMobile = dto.ContactPersonMobile;
            model.Latitude = dto.Latitude;
            model.Longitude = dto.Longitude;
            model.DistanceInMeters = dto.DistanceInMeters;
            model.ClientLogo = dto.ClientLogo;
            model.ZipCode = dto.ZipCode;
            model.Country = dto.Country;
            model.State = dto.State;
            model.NotifyViaEmail = dto.NotifyViaEmail;
            model.ClientNumber = dto.ClientNumber;
            try
            {
                if (model.Clients_ID > 0)
                {
                    // _uow.ClientsRepository.Update(model);
                    _connection.UpdateClient(model);
                    TempData["imageTemp"] = string.Empty;
                }
                else
                {
               long gg=     CreateUerprofile(dto);
                    model.UsersProfile_ID = gg;

                    var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                    var prefix = "CL-" + branch.ProfileCode;
                    model.ClientCode = storeDb.ClientGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                    //Account Creation
                    var headAccount = _uow.ChartofAccountRepository.GetByID(dto.HeadAccountID);
                    if (headAccount != null)
                    {
                        ChartofAccount chartAcc = new ChartofAccount();
                        string getLatestAccountCode = storeDb.ChartofAccountGenerateCode(headAccount.Account_Code).FirstOrDefault();
                        chartAcc.Account_Code = headAccount.Account_Code + "" + getLatestAccountCode;
                        chartAcc.Parent_Account_ID = headAccount.AccountID;
                        chartAcc.Account_Level = 4;
                        chartAcc.Account_Level1 = headAccount.Account_Level1;
                        chartAcc.Account_Level2 = headAccount.Account_Level2;
                        chartAcc.Account_Level3 = headAccount.Account_Level3;
                        chartAcc.Account_Level4 = headAccount.Account_Level4;
                        chartAcc.AccountGroupID = headAccount.AccountGroupID;
                        chartAcc.BranchID = BranchID;
                        chartAcc.OrganizationID = OrganizationID;
                        chartAcc.Account_Name = "(" + model.ClientCode + ") " + model.Title;
                        chartAcc.Account_Class = headAccount.Account_Class;
                        chartAcc.EntryUserID = LoginUserID;
                        chartAcc.EntryDate = BusinessManager.DateTimeNow();
                        chartAcc.IS_Active = true;
                        _uow.ChartofAccountRepository.Insert(chartAcc);
                        _uow.Save();
                        model.AccountID = chartAcc.AccountID;
                    }
                    //End

                    model.CreatedBy = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
              
                    //  _uow.ClientsRepository.Insert(model);
                    _connection.InsertClient(model);


                    // _uow.Save();

                }

              

            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        //[HttpPost]
        //public JsonResult CheckField(string field, string value)
        //{
        //    bool isFieldUsed = _connection.ClientCheckIfFieldExists(field, value);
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
        public JsonResult CheckContactPersonMobile(string contactPersonMobile)
        {
            var result = _connection.CheckPhoneExists(contactPersonMobile);
            return Json(new { isFieldUsed = result.Flag, message = result.Message });
        }

        [HttpPost]
        public JsonResult CheckClientNumberPersonMobile(string ClientNumber)
        {
            var result = _connection.CheckClientNumberExists(ClientNumber);
            return Json(new { isFieldUsed = result.Flag, message = result.Message });
        }

        public void sendEmailToStaff(ClientsV1DTO dto)
        {
            if (dto.NotifyViaEmail)
            {
                string CompnayName = ConfigurationManager.AppSettings["CompnayName"].ToString();

                var eo = new EmailMessageObject();
                var strmailto = dto.Email;
                eo.MailTo = strmailto.Split(",".ToCharArray());
                eo.FromEmail = "noreply@swiftexsecurity.com";
                eo.Subject = "Welcome to " + CompnayName + "! Your Account Details Enclosed";
                String msgbody = "Dear " + dto.ContactPerson + "," + "<br/><br/>" + "We are delighted to welcome you to our team at Shieldex Security. Your role is integral to our operations, and we are excited to have you on board." + "<br/><br/>" + "Please find your login credentials below :" + "<br/>" + "Email : " + dto.Email + "<br/>" + "Password : " + dto.Password + "<br/><br/>" + "If you have any questions or require assistance, please do not hesitate to contact us." + "<br/>" + "Once again, welcome to Swiftex. We look forward to a productive and successful journey together!" + "<br/><br/>" + "Best Regards," + "<br/>" + CompnayName + " Team";
                var strBody = msgbody;
                string formattinghtml = strBody;
                eo.Body = formattinghtml;
                BusinessManager.SendEmail(ref eo);
            }
          
        }
        private void BindDropDown()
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
            var head = _uow.ChartofAccountRepository.Get().Where(a => a.Account_Level == 3 & a.AccountGroupID == (int)HeadAccountsEnum.Client
                & a.BranchID == BranchID & a.OrganizationID == OrganizationID).ToList();
            List<SelectListItem> HeadAccountsList = new SelectList(head, "AccountID", "Account_Name").ToList();
            ViewBag.HeadAccounts = HeadAccountsList;
            var type = _uow.ClientsTypeRepository.Get();
            List<SelectListItem> typeList = new SelectList(type, "ClientsType_ID", "TypeTitle").ToList();
            ViewBag.ClientType = typeList;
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