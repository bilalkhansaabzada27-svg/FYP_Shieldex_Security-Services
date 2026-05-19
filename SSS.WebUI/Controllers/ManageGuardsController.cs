using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.EF;
using SSS.Common;
using SSS.Common.DTO;
using SSS.Repo;
using SSS.Repo.Model;
using System.Configuration;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]

    public class ManageGuardsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        MyRepository __connection = new MyRepository();
        // GET: ManageGuards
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
            var guards = _uow.GuardsListRepository.GetFromProc("GuardsList " + OrganizationID + "," + BranchID);
            Session.Remove("GuardEducationList");
            Session.Remove("GuardAttachmentList");

            var gd = guards.Where(a=>a.GuardsTypeID != (int)EnumguardType.Staff);

            return View(gd);
        }
        public ActionResult LeftGuard()
        {
            return View();
        }
        public ActionResult BindLeftGuard()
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
            var guards = _uow.LeftGuardsListRepository.GetFromProc("LeftGuardsList " + OrganizationID + "," + BranchID);
            Session.Remove("GuardEducationList");
            Session.Remove("GuardAttachmentList");

            return View(guards);
        }

        public long CreateUerprofile(GuardDTO gd)
        {
         //   UserDTO dto = new UserDTO();
        

            long userProfileId = 0;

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
            model.Address = gd.CurrentAddress;
            model.City = gd.Tehsil;
            model.CreatedBy = LoginUserID;
            model.CreatedDate =DateTime.Now;
            model.Email = gd.Email;
            model.FatherName = gd.FatherName;
            model.IsDeleted = false;
            model.MobileNumber = gd.Phone ;
            model.Note = "";
            model.Password = gd.Password;
            model.ProfileCode ="-";
            model.UserName = gd.Email;
            model.FirstName = gd.FirstName;
            model.LastName = gd.LastName;
            model.UsersProfileStatus_ID = 1;
            model.UsersProfileType_ID = 5;
            model.UsersProfile_ID = 0;
            model.Organization_ID = OrganizationID;
            model.Branch_ID = BranchID;
            model.DateOfBirth = DateTime.Now.AddDays(800) ;
            model.Gender ="-";
            model.Phone = gd.Phone;
            try
            {
              
                   
                        model.ProfilePhoto = AppConstants.DefaultImage;
                    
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
            GuardDTO dto = new GuardDTO();
            dto.SecurityLicenseExpiry = DateTime.Today.AddYears(1);
            dto.DateOfBirth= DateTime.Today.AddYears(-20);
            int clientIdforDefaultPay = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ClientID"]);

            var salaryTypes = new List<SelectListItem>
            {
            new SelectListItem { Value = "Hourly", Text = "Hourly" },
            new SelectListItem { Value = "Fixed Pay", Text = "Fixed Pay" }
            };
            // Set the default value based on ClientID
            if (clientIdforDefaultPay == Convert.ToInt32(SSS.Common.EnumClientId.SGS))
            {
                dto.SalaryType = "Fixed Pay";
            }
            else if (clientIdforDefaultPay == Convert.ToInt32(SSS.Common.EnumClientId.Swift))
            {
                dto.SalaryType = "Hourly";
            }

            // Populate the SalaryTypes property
            dto.SalaryTypes = new SelectList(salaryTypes, "Value", "Text", dto.SalaryType);

           
            dto.JoiningDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.SecurityLicenseExpiry = DateTime.Today.AddDays(180);
            dto.DateOfBirth=DateTime.Now.AddYears(-20);
            dto.ExpiryDate = DateTime.Now.AddYears(1);

            if (id > 0)
            {
              //  var model = _uow.GuardRepository.GetByID(id);
                MyRepository r = new MyRepository();
                var model = r.GetGuardDetailbyIds(id);
                dto.SocialSecurityNumber = model.SocialSecurityNumber;
                dto.Account_ID = model.Account_ID;
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedDate = model.CreatedDate;
                dto.District = model.District;
                dto.EubiRate = model.EubiRate;
                dto.FatherName = model.FatherName;
                dto.Gender = model.Gender;
                dto.GuardCode = model.GuardCode;
                dto.GuardName = model.GuardName;
                dto.GuardsStatus_ID = model.GuardsStatus_ID;
                dto.GuardsType_ID = model.GuardsType_ID;
                dto.Guards_ID = model.Guards_ID;
                dto.IdCardNumber = model.IdCardNumber;
                dto.IsDeleted = model.IsDeleted;
                dto.JoiningDate = model.JoiningDate.ToString();
                dto.LambardarVerification = model.LambardarVerification;
                dto.NameOfWitness = model.NameOfWitness;
                dto.Organization_ID = model.Organization_ID;
                dto.Pay = model.Pay;
                dto.PessiRate = model.PessiRate;
                dto.Phone = model.Phone;
                dto.Photo = model.Photo;
                TempData["imageTemp"] = model.Photo;
                TempData["Form_I9"] = model.Form_I9;
                TempData["Form_W4"] = model.Form_W4;
                TempData["SecurityGuardLicense"] = model.SecurityGuardLicense;
                TempData["GovernmentID"] = model.GovernmentID;
                TempData["SocialSecurityCard"] = model.SocialSecurityCard;
                dto.SalaryType = model.SalaryType;
                dto.FirstName = model.FirstName;
                dto.LastName = model.LastName;

                dto.PoliceStation = model.PoliceStation;
                dto.PoliceStationVerification = model.PoliceStationVerification;
                dto.PostOffice = model.PostOffice;
                dto.SupervisorName = model.SupervisorName;
                dto.SupervisorReport = model.SupervisorReport;
                dto.Tehsil = model.Tehsil;
                dto.WitnessCNIC = model.WitnessCNIC;
                dto.WitnessContactNo = model.WitnessContactNo;
                if (model.DateOfBirth!=null)
                {
                    dto.DateOfBirth = model.DateOfBirth;
                }
                dto.CreatedBy = model.CreatedBy;
                dto.CurrentAddress = model.CurrentAddress;
                dto.PermanentAddress = model.PermanentAddress;
                dto.Religion = model.Religion;
                dto.IsExit=model.IsExit;
                dto.ExitDate=model.ExitDate;

                dto.SecurityLicenseExpiry = model.SecurityLicenseExpiry;
                dto.SocialSecurityNumber = model.SocialSecurityNumber;
                dto.Form_I9 = model.Form_I9;
                dto.Form_W4 = model.Form_W4;
                dto.FirstName = model.FirstName;
                dto.LastName = model.LastName;
                dto.IsSupervisor = model.IsSupervisor;
                dto.LeavePolicyId = model.LeavePolicyId;
                dto.UsersProfile_ID = model.UsersProfile_ID;


                //education
                List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();
                var listEdu = _uow.GuardsEducationRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                foreach (var item in listEdu)
                {
                    GuardEducationDTO doc = new GuardEducationDTO();
                    doc.ID = eduDTO.Count() + 1;
                    doc.Degree = item.Degree;
                    doc.CompletionYear = item.CompletionYear;
                    doc.Institute = item.Institute;
                    eduDTO.Add(doc);
                    Session["GuardEducationList"] = eduDTO;
                }
                //attachment
                List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();

                //   var listAtt = _uow.GuardsAttachmentsRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                MyRepository r2 = new MyRepository();

             var    listAtt = r2.GetGuardsAttachments(model.Guards_ID);
                foreach (var item in listAtt)
                {
                    SSS.Repo.Model.GuardsAttachment doc = new SSS.Repo.Model.GuardsAttachment();

                    doc.ID = attDTO.Count() + 1;
                    doc.Attached = item.Attached;
                    doc.Comments = item.Comments;
                    doc.Title = item.Title;
                    doc.ExpiryDate = item.ExpiryDate;

                    attDTO.Add(doc);
                    Session["GuardAttachmentList"] = attDTO;
                }
                
            }
            BindDropDown();

       
            return View(dto);
        }
        [HttpPost]
        public string Crud(GuardDTO dto, HttpPostedFileBase PostedPhoto)
        {
            if (dto.IsSupervisor)
            {
                dto.GuardsType_ID = 2;// set guard as Super wiser if is superwise flage set
            }
            dto.GuardName = dto.FirstName +" "+ dto.LastName;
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
            SP_GuardDetailbyId model = new SP_GuardDetailbyId();
        
            GuardsEducation education = new GuardsEducation();
            SSS.Repo.Model.GuardsAttachment attachement = new SSS.Repo.Model.GuardsAttachment();
            model.SocialSecurityNumber = dto.SocialSecurityNumber;

            dto.SalaryTypes = new List<SelectListItem>
        {
            new SelectListItem { Value = "Hourly", Text = "Hourly" },
            new SelectListItem { Value = "Fixed Pay", Text = "Fixed Pay" }
        };


            model.Account_ID = dto.Account_ID;
            model.Branch_ID = dto.Branch_ID;
            model.CreatedDate = dto.CreatedDate;
            model.District = dto.District;
            model.EubiRate = dto.EubiRate;
            model.FatherName = dto.FatherName;
            model.Gender = dto.Gender;
            model.GuardCode = dto.GuardCode;
            model.GuardName = dto.GuardName;
            model.GuardsStatus_ID = dto.GuardsStatus_ID;
            model.GuardsType_ID = dto.GuardsType_ID;
            model.Guards_ID = dto.Guards_ID;
            model.IdCardNumber = dto.IdCardNumber;
            model.IsDeleted = dto.IsDeleted;
            model.JoiningDate = dto.JoiningDate;
            model.LambardarVerification = dto.LambardarVerification;
            model.NameOfWitness = dto.NameOfWitness;
            model.Organization_ID = dto.Organization_ID;
            model.Pay = dto.Pay;
            model.PessiRate = dto.PessiRate;
            model.Phone = dto.Phone;
            model.Photo = dto.Photo;
            model.PoliceStation = dto.PoliceStation;
            model.PoliceStationVerification = dto.PoliceStationVerification;
            model.PostOffice = dto.PostOffice;
            model.SupervisorName = dto.SupervisorName;
            model.SupervisorReport = dto.SupervisorReport;
            model.Tehsil = dto.Tehsil;
            model.WitnessCNIC = dto.WitnessCNIC;
            model.WitnessContactNo = dto.WitnessContactNo;
            model.FirstName = dto.FirstName;
            model.LastName = dto.LastName;
            model.IsSupervisor = dto.IsSupervisor;
            if (!string.IsNullOrEmpty(dto.DateOfBirth.ToShortTimeString()))
            {
                model.DateOfBirth = dto.DateOfBirth;
            }
            model.CreatedBy = dto.CreatedBy;
            model.CurrentAddress = dto.CurrentAddress;
            model.PermanentAddress = dto.PermanentAddress;
            model.Religion = dto.Religion;
            model.SecurityLicenseExpiry = dto.SecurityLicenseExpiry;
            model.SalaryType = dto.SalaryType;
            model.LeavePolicyId = dto.LeavePolicyId;
            try
            {

                if (model.Guards_ID > 0)
                {

                    if (dto.Form_I9Posted != null)
                    {
                        model.Form_I9 = UploadImage(AppConstants.GuardPhoto, dto.Form_I9Posted);
                    }
                    else
                    {
                        model.Form_I9 = Convert.ToString(TempData["Form_I9"]);

                    }

                    if (dto.Form_W4Posted != null)
                    {
                        model.Form_W4 = UploadImage(AppConstants.GuardPhoto, dto.Form_W4Posted);
                    }
                    else
                    {
                        model.Form_W4 = Convert.ToString(TempData["Form_W4"]);

                    }

                    if (dto.SocialSecurityCard != null)
                    {
                        model.SocialSecurityCard = UploadImage(AppConstants.GuardPhoto, dto.SocialSecurityCard);
                    }
                    else
                    {
                        model.SocialSecurityCard = Convert.ToString(TempData["SocialSecurityCard"]);

                    }

                    if (dto.GovernmentID != null)
                    {
                        model.GovernmentID = UploadImage(AppConstants.GuardPhoto, dto.GovernmentID);
                    }
                    else
                    {
                        model.GovernmentID = Convert.ToString(TempData["GovernmentID"]);

                    }

                    if (dto.SecurityGuardLicense != null)
                    {
                        model.SecurityGuardLicense = UploadImage(AppConstants.GuardPhoto, dto.SecurityGuardLicense);
                    }
                    else
                    {
                        model.SecurityGuardLicense = Convert.ToString(TempData["SecurityGuardLicense"]);

                    }

                    if (dto.PhotoPosted != null)
                    {
                        model.Photo = UploadImage(AppConstants.GuardPhoto, dto.PhotoPosted);
                    }
                    else
                    {
                        model.Photo = Convert.ToString(TempData["imageTemp"]);
                    }
                    var listEdu = _uow.GuardsEducationRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                    foreach (var item in listEdu)
                    {
                        _uow.GuardsEducationRepository.Delete(item);
                        _uow.Save();
                    }
                    var listAtt = _uow.GuardsAttachmentsRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                    foreach (var iem in listAtt)
                    {
                        _uow.GuardsAttachmentsRepository.Delete(iem);
                        _uow.Save();
                    }

                    List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();
                    if (Session["GuardAttachmentList"] != null)
                    {
                        attDTO = Session["GuardAttachmentList"] as List<SSS.Repo.Model.GuardsAttachment>;
                    }
                    foreach (var at in attDTO)
                    {
                        attachement.Attached = at.Attached;
                        attachement.Comments = at.Comments;
                        attachement.Title = at.Title;
                        attachement.Guards_ID = model.Guards_ID;
                        attachement.ExpiryDate = at.ExpiryDate;
                        MyRepository docr = new MyRepository();
                        docr.SaveGuardsAttachment(attachement);
                        //_uow.GuardsAttachmentsRepository.Insert(attachement);
                        //_uow.Save();

                    }

                    List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();
                    if (Session["GuardEducationList"] != null)
                    {
                        eduDTO = Session["GuardEducationList"] as List<GuardEducationDTO>;
                    }
                    foreach (var ed in eduDTO)
                    {
                            education.CompletionYear = ed.CompletionYear;
                            education.Degree = ed.Degree;
                            education.Institute = ed.Institute;
                            education.Guards_ID = model.Guards_ID;
                            _uow.GuardsEducationRepository.Insert(education);
                        _uow.Save();
                    }

                    MyRepository my = new MyRepository();
                    
                    model.UsersProfile_ID = dto.UsersProfile_ID;
                    my.UpdateGuardDetails(model);  // update guard details
                   // _uow.GuardRepository.Update(model);
                    _uow.Save();

                }
                else
                {
                    var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                    // var prefix = "GD-" + branch.ProfileCode;
                    var prefix =   branch.ProfileCode;
                    model.GuardCode = storeDb.GuardGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                    if (dto.PhotoPosted != null)
                    {
                        model.Photo = UploadImage(AppConstants.GuardPhoto, dto.PhotoPosted);
                    }
                    else
                    {
                        model.Photo = AppConstants.DefaultImage;
                    }

                    if (dto.Form_I9Posted != null)
                    {
                        model.Form_I9 = UploadImage(AppConstants.GuardPhoto, dto.Form_I9Posted);
                    }

                    if (dto.Form_W4Posted != null)
                    {
                        model.Form_W4 = UploadImage(AppConstants.GuardPhoto, dto.Form_W4Posted);
                    }


                    if (dto.SocialSecurityCard != null)
                    {
                        model.SocialSecurityCard = UploadImage(AppConstants.GuardPhoto, dto.SocialSecurityCard);
                    }
                    else
                    {
                        model.SocialSecurityCard = Convert.ToString(TempData["SocialSecurityCard"]);

                    }

                    if (dto.GovernmentID != null)
                    {
                        model.GovernmentID = UploadImage(AppConstants.GuardPhoto, dto.GovernmentID);
                    }
                    else
                    {
                        model.GovernmentID = Convert.ToString(TempData["GovernmentID"]);

                    }

                    if (dto.SecurityGuardLicense != null)
                    {
                        model.SecurityGuardLicense = UploadImage(AppConstants.GuardPhoto, dto.SecurityGuardLicense);
                    }
                    else
                    {
                        model.SecurityGuardLicense = Convert.ToString(TempData["SecurityGuardLicense"]);

                    }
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
                        chartAcc.Account_Name = "("+ model.GuardCode + ") " + model.GuardName;
                        chartAcc.Account_Class = headAccount.Account_Class;
                        chartAcc.EntryUserID = LoginUserID;
                        chartAcc.EntryDate = BusinessManager.DateTimeNow();
                        chartAcc.IS_Active = true;
                        _uow.ChartofAccountRepository.Insert(chartAcc);
                        _uow.Save();
                        model.Account_ID = chartAcc.AccountID;
                    }
                    //End

                    model.CreatedBy = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    model.IsDeleted = false;
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    model.Gender = "Male";
                  //  model.JoiningDate = BusinessManager.DateTimeNow();

                    using (MyRepository r=new MyRepository())
                    {
                        SP_GuardDetailbyId gd = new SP_GuardDetailbyId();

                        gd.Account_ID = model.Account_ID;
                        gd.Branch_ID = (int)model.Branch_ID;
                        gd.CreatedDate = model.CreatedDate;
                        gd.District = model.District;
                        gd.EubiRate = dto.EubiRate;
                        gd.FatherName = model.FatherName;
                        gd.Gender = model.Gender;
                        gd.GuardCode = model.GuardCode;
                        gd.GuardName = model.GuardName;
                        gd.GuardsStatus_ID = model.GuardsStatus_ID;
                        gd.GuardsType_ID = model.GuardsType_ID;

                        gd.IdCardNumber = model.IdCardNumber;
                        gd.IsDeleted = false;
                        gd.JoiningDate =DateTime.Now.ToShortDateString();
                        gd.LambardarVerification = model.LambardarVerification;
                        gd.NameOfWitness = model.NameOfWitness;
                        gd.Organization_ID = (int)model.Organization_ID;
                        gd.Pay = model.Pay;
                        gd.PessiRate = dto.PessiRate;
                        gd.Phone = model.Phone;
                        gd.Photo = model.Photo;
                        gd.PoliceStation = model.PoliceStation;
                        gd.PoliceStationVerification = model.PoliceStationVerification;
                        gd.PostOffice = model.PostOffice;
                        gd.SupervisorName = model.SupervisorName;
                        gd.SupervisorReport = model.SupervisorReport;
                        gd.Tehsil = model.Tehsil;
                        gd.WitnessCNIC = model.WitnessCNIC;
                        gd.WitnessContactNo = model.WitnessContactNo;
                        if (!string.IsNullOrEmpty(dto.DateOfBirth.ToShortTimeString()))
                        {
                            gd.DateOfBirth = dto.DateOfBirth;
                        }
                        gd.CreatedBy = (long)model.CreatedBy;
                        gd.CurrentAddress = model.CurrentAddress;
                        gd.PermanentAddress = model.PermanentAddress;
                        gd.Religion = model.Religion;
                        gd.Photo = model.Photo;
                        gd.UsersProfile_ID = 2;
                        gd.JoiningDate = DateTime.Now.ToShortDateString();
                       // gd.DateOfBirth = DateTime.Now.ToShortDateString();

                        gd.CreatedBy = LoginUserID;
                        gd.CreatedDate = BusinessManager.DateTimeNow();
                        gd.IsDeleted = false;
                        gd.Organization_ID = OrganizationID;
                        gd.Branch_ID = BranchID;
                        gd.Gender = "Male";
                        gd.SecurityLicenseExpiry = dto.SecurityLicenseExpiry;
                        gd.SocialSecurityNumber = dto.SocialSecurityNumber;
                        gd.Form_I9 = model.Form_I9;
                        gd.Form_W4 = model.Form_W4;
                        gd.SalaryType = model.SalaryType;
                        gd.FirstName = model.FirstName;
                        gd.LastName = model.LastName;
                        gd.SocialSecurityCard = model.SocialSecurityCard;
                        gd.SecurityGuardLicense = model.SecurityGuardLicense;
                        gd.GovernmentID= model.GovernmentID;
                        gd.IsSupervisor = model.IsSupervisor;
                        long ufid = CreateUerprofile(dto);
                        gd.UsersProfile_ID =(int) ufid;
                        gd.LeavePolicyId = model.LeavePolicyId;

                        model.Guards_ID=r.InsertGuardAndReturnID(gd);
                        //int guardsIdForBalance = Convert.ToInt32(model.Guards_ID);
                        //InsertLeaveBalance(gd , guardsIdForBalance);
                        try
                        {
                            sendEmailToGuard(dto);                           
                        }
                        catch
                        {
                           //Here you can handle your errors
                        }
                        
                        
                    }

                    //_uow.GuardRepository.Insert(model);
                    //_uow.Save();
                    List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();
                    if (Session["GuardAttachmentList"] != null)
                    {
                        attDTO = Session["GuardAttachmentList"] as List<SSS.Repo.Model.GuardsAttachment>;
                    }
                    foreach (var at in attDTO)
                    {
                        attachement.Attached = at.Attached;
                        attachement.Comments = at.Comments;
                        attachement.Title = at.Title;
                        attachement.Guards_ID = model.Guards_ID;
                        attachement.ExpiryDate = at.ExpiryDate;
                        MyRepository docr = new MyRepository();
                        docr.SaveGuardsAttachment(attachement);
                        //attachement.Attached = at.Photo;
                        //attachement.Comments = at.AttachedComments;
                        //attachement.Title = at.AttachedFileTitle;
                        //attachement.Guards_ID = model.Guards_ID;
                        //_uow.GuardsAttachmentsRepository.Insert(attachement);
                        //_uow.Save();

                    }
                    List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();
                    if (Session["GuardEducationList"] != null)
                    {
                        eduDTO = Session["GuardEducationList"] as List<GuardEducationDTO>;
                    }
                    foreach (var ed in eduDTO)
                    {
                        education.CompletionYear = ed.CompletionYear;
                        education.Degree = ed.Degree;
                        education.Institute = ed.Institute;
                        education.Guards_ID = model.Guards_ID;
                        _uow.GuardsEducationRepository.Insert(education);
                        _uow.Save();

                    }
                    _uow.Save();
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
        //    bool isFieldUsed = __connection.CheckIfFieldExists(field, value);
        //    return Json(new { isFieldUsed = isFieldUsed });
        //}

        [HttpPost]
        public JsonResult CheckFieldEmail(string field, string value)
        {
            bool isFieldUsed = false;
            string message = string.Empty;

            if (field.Equals("Email", StringComparison.OrdinalIgnoreCase))
            {
                var result = __connection.CheckEmailExists(value);
                isFieldUsed = result.Flag;
                message = result.Message;
            }

            // Add similar checks for other fields if needed

            return Json(new { isFieldUsed = isFieldUsed, message = message });
        }

        [HttpPost]
        public JsonResult CheckFieldPhone(string phone)
        {
            var result = __connection.CheckPhoneExists(phone);
           return Json(new { isFieldUsed = result.Flag, message = result.Message });



        }

        public ActionResult BindEducation(GuardDTO dto)
        {
            if (!String.IsNullOrEmpty(dto.Degree))
            {
                AddEducation(dto.Degree, dto.CompletionYear, dto.Institute);
            }
            ModelState.Clear();         
            List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();
            if (Session["GuardEducationList"] != null)
            {
                eduDTO = Session["GuardEducationList"] as List<GuardEducationDTO>;
            }
            return View(eduDTO);
        }
        public void AddEducation(string title, string year, string institute)
        {
            List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();

            if (Session["GuardEducationList"] != null)
            {
                eduDTO = Session["GuardEducationList"] as List<GuardEducationDTO>;
            }
                GuardEducationDTO doc = new GuardEducationDTO();
            doc.ID = eduDTO.Count() + 1;
                doc.Degree = title;
                doc.CompletionYear = year;
                doc.Institute = institute;
                eduDTO.Add(doc);
                Session["GuardEducationList"] = eduDTO;
        }
        public ActionResult RemoveEducation(int id)
        {
            List<GuardEducationDTO> docList = new List<GuardEducationDTO>();

            if (Session["GuardEducationList"] != null)
            {
                docList = Session["GuardEducationList"] as List<GuardEducationDTO>;
            }
                docList.Remove(docList.Single(a => a.ID == id));
                Session["GuardEducationList"] = docList;
            return RedirectToAction("BindEducation");
        }
        public ActionResult BindAttachment(GuardDTO dto)
        {
            if (!String.IsNullOrEmpty(dto.AttachedFileTitle))
            {
                AddAttachement(dto.AttachedFileTitle, dto.AttachedFile, dto.AttachedComments,dto.ExpiryDate);

            }
            List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();
            if (Session["GuardAttachmentList"] != null)
            {
                attDTO = Session["GuardAttachmentList"] as List<SSS.Repo.Model.GuardsAttachment>;
            }
            return View(attDTO);
        }

        public void AddAttachement(string title, HttpPostedFileBase file, string coments,DateTime expirdate)
        {
            List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();

            if (Session["GuardAttachmentList"] != null)
            {
                attDTO = Session["GuardAttachmentList"] as List<SSS.Repo.Model.GuardsAttachment>;
            }
            SSS.Repo.Model.GuardsAttachment doc = new SSS.Repo.Model.GuardsAttachment();
            if (file != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + file.FileName;
                file.SaveAs(HttpContext.Server.MapPath("~/Uploads/GuardPhoto/") + fileName);
                doc.Attached = fileName;
              

            }
            doc.ID = attDTO.Count() + 1;
                doc.Comments = coments;
                doc.Title = title;
            doc.ExpiryDate = expirdate;
                attDTO.Add(doc);
                Session["GuardAttachmentList"] = attDTO;
        }
        public ActionResult RemoveAttachement(int ID)
        {
            List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();

            if (Session["GuardAttachmentList"] != null)
            {
                attDTO = Session["GuardAttachmentList"] as List<SSS.Repo.Model.GuardsAttachment>;
            }
                attDTO.Remove(attDTO.Single(a => a.ID == ID));
                Session["GuardAttachmentList"] = attDTO;
            return RedirectToAction("BindAttachment");
        }
        // exit guard flag set to true
        public ActionResult ExitGuards(int id, string date="")
        {
            var model = _uow.GuardRepository.GetByID(id);
            if (model!=null)
            {
                if (!string.IsNullOrEmpty(date))
                {
                    model.IsExit = true;
                    model.ExitDate = Convert.ToDateTime(date);
                }
                else
                {
                    model.IsExit = null;
                    model.ExitDate = null;
                }
                _uow.GuardRepository.Update(model);
                _uow.Save();
            }
            return View();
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
            var head = _uow.ChartofAccountRepository.Get().Where(a => a.Account_Level == 3 & a.AccountGroupID == (int)HeadAccountsEnum.Staff
                & a.BranchID == BranchID & a.OrganizationID == OrganizationID).ToList();
            List<SelectListItem> HeadAccountsList = new SelectList(head, "AccountID", "Account_Name").ToList();
            ViewBag.HeadAccounts = HeadAccountsList;
            // OLD CODE OF THE GUARD DROPDOWN
            //var type = _uow.GuardsTypeRepository.Get();
            //List<SelectListItem> typeList = new SelectList(type, "GuardsType_ID", "TypeTitle").ToList();
            //ViewBag.GuardType = typeList;
            var status = _uow.GuardsStatusRepository.Get();
            List<SelectListItem> statusList = new SelectList(status, "GuardsStatus_ID", "StatusTitle").ToList();
            ViewBag.GuardStatus = statusList;
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();

            var religion = new SelectList(_lookUpRepository.GetReligionList(SSS.Repo.GlobalSettings.CountryId()), "Title", "Title").ToList();
            ViewBag.ReligionList = religion;
            var gender = new SelectList(_lookUpRepository.GetGender(), "Title", "Title").ToList();
            ViewBag.Genders = gender;

            var leavePolicy = __connection.GetLeavePolicy();
            ViewBag.LeavePolicy = new SelectList(leavePolicy , "LeavePolicyId" , "Name");

            var guardType = __connection.GetGuardTypesForDropdown();

            guardType = guardType.Where(w => w.GuardsType_ID != 2).ToList();
            ViewBag.GuardTypeForDropdown = new SelectList(guardType, "GuardsType_ID" , "TypeTitle");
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
        public void sendEmailToGuard(GuardDTO dto)
        {
            if (dto.NotifyViaEmail)
            {
                string CompnayName = ConfigurationManager.AppSettings["CompnayName"].ToString();
                var eo = new EmailMessageObject();
                var strmailto = dto.Email;
                eo.MailTo = strmailto.Split(",".ToCharArray());
                eo.FromEmail = "noreply@swiftexsecurity.com";
                eo.Subject = "Welcome to "+ CompnayName + "! Your Account Details Enclosed";
                String msgbody = "Dear " + dto.GuardName + "," + "<br/><br/>" + "We are thrilled to have you on board as a new member of our security team. Your role is crucial in maintaining the safety and security of our clients." + "<br/><br/>" + "Please find your login credentials below :" + "<br/>" + "Email :  " + dto.Email + "<br/>" + "Password :  " + dto.Password + "<br/><br/>" + "If you have any questions or need assistance, feel free to Contact Us." + "<br/>" + "Welcome once again, and we look forward to working with you!" + "<br/><br/>" + "Best Regards," + "<br/>" + CompnayName + "  Team";
                var strBody = msgbody;
                string formattinghtml = strBody;
                eo.Body = formattinghtml;
                BusinessManager.SendEmail(ref eo);
            }
           
        }
        public void InsertLeaveBalance(SP_GuardDetailbyId gd, int guardsIdForBalance)
        {
            //int LoginUserId = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int LoginUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            GuardLeaveBalance balance = new GuardLeaveBalance();
            var leavePolicyDetail = __connection.GetLeavePolicyByID(gd.LeavePolicyId);
            balance.Guard_ID = guardsIdForBalance;
            balance.CreatedBy_UserID = LoginUserId;
            balance.CreatedDateTime = DateTime.Now;
            balance.AnnualLeaveBalance = leavePolicyDetail.AnnualLeave;
            balance.FuneralLeaveBalance = leavePolicyDetail.FuneralLeave;
            balance.SickLeaveBalance = leavePolicyDetail.SickLeave;
            __connection.InsertGuardsLeaveBalance(balance);
        }
    }
}